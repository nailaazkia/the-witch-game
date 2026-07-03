import sys
import json
import urllib.request
import urllib.parse
import traceback

# Utility to log debug information to stderr so it doesn't pollute stdout (which is used for MCP)
def log(msg):
    sys.stderr.write(f"[Unity MCP] {msg}\n")
    sys.stderr.flush()

# Call the Unity local HTTP server
def call_unity_api(action, param=None):
    url = f"http://localhost:21025/?action={action}"
    if param:
        url += f"&param={urllib.parse.quote(param)}"
    
    log(f"Requesting Unity API: {url}")
    try:
        req = urllib.request.Request(url, method="GET")
        with urllib.request.urlopen(req, timeout=3.0) as response:
            return response.read().decode("utf-8")
    except Exception as e:
        log(f"Error connecting to Unity Editor: {str(e)}")
        return json.dumps({
            "status": "error",
            "message": f"Could not connect to Unity Editor on port 21025. Make sure the Unity Editor is running and the UnityMcpBridge script is compiled. Error: {str(e)}"
        })

# Main processing loop
def main():
    log("Unity MCP Server starting up...")
    
    while True:
        try:
            line = sys.stdin.readline()
            if not line:
                break
                
            req = json.loads(line)
            
            # Check JSON-RPC formatting
            if "method" not in req:
                continue
                
            method = req["method"]
            req_id = req.get("id")
            
            log(f"Received request: {method} (ID: {req_id})")
            
            # --- 1. INITIALIZE ---
            if method == "initialize":
                res = {
                    "jsonrpc": "2.0",
                    "id": req_id,
                    "result": {
                        "protocolVersion": "2024-11-05",
                        "capabilities": {
                            "tools": {}
                        },
                        "serverInfo": {
                            "name": "unity-editor-bridge",
                            "version": "1.0.0"
                        }
                    }
                }
                sys.stdout.write(json.dumps(res) + "\n")
                sys.stdout.flush()
                
            # --- 2. INITIALIZED NOTIFICATION ---
            elif method == "notifications/initialized":
                # Acknowledge and continue
                log("Client initialized successfully.")
                continue
                
            # --- 3. LIST TOOLS ---
            elif method == "tools/list":
                tools_list = [
                    {
                        "name": "unity_play",
                        "description": "Start playing the active scene in the Unity Editor.",
                        "inputSchema": {
                            "type": "object",
                            "properties": {}
                        }
                    },
                    {
                        "name": "unity_stop",
                        "description": "Stop playing/running the active scene in the Unity Editor.",
                        "inputSchema": {
                            "type": "object",
                            "properties": {}
                        }
                    },
                    {
                        "name": "unity_pause",
                        "description": "Toggle the pause state of the game execution in the Unity Editor.",
                        "inputSchema": {
                            "type": "object",
                            "properties": {}
                        }
                    },
                    {
                        "name": "unity_get_hierarchy",
                        "description": "Retrieve the full list and hierarchy tree of all GameObjects in the active scene.",
                        "inputSchema": {
                            "type": "object",
                            "properties": {}
                        }
                    },
                    {
                        "name": "unity_get_details",
                        "description": "Inspect and retrieve detailed specifications of a GameObject (components, tag, layer, transformation).",
                        "inputSchema": {
                            "type": "object",
                            "properties": {
                                "objectName": {
                                    "type": "string",
                                    "description": "The exact name of the GameObject to inspect."
                                }
                            },
                            "required": ["objectName"]
                        }
                    },
                    {
                        "name": "unity_select_object",
                        "description": "Select and frame (ping) a GameObject in the Unity Editor hierarchy.",
                        "inputSchema": {
                            "type": "object",
                            "properties": {
                                "objectName": {
                                    "type": "string",
                                    "description": "The exact name of the GameObject to select."
                                }
                            },
                            "required": ["objectName"]
                        }
                    }
                ]
                
                res = {
                    "jsonrpc": "2.0",
                    "id": req_id,
                    "result": {
                        "tools": tools_list
                    }
                }
                sys.stdout.write(json.dumps(res) + "\n")
                sys.stdout.flush()
                
            # --- 4. CALL TOOL ---
            elif method == "tools/call":
                params = req.get("params", {})
                tool_name = params.get("name")
                args = params.get("arguments", {})
                
                log(f"Calling tool: {tool_name} with args {args}")
                
                result_text = ""
                is_error = False
                
                if tool_name == "unity_play":
                    result_text = call_unity_api("play")
                elif tool_name == "unity_stop":
                    result_text = call_unity_api("stop")
                elif tool_name == "unity_pause":
                    result_text = call_unity_api("pause")
                elif tool_name == "unity_get_hierarchy":
                    result_text = call_unity_api("hierarchy")
                elif tool_name == "unity_get_details":
                    obj_name = args.get("objectName")
                    result_text = call_unity_api("details", obj_name)
                elif tool_name == "unity_select_object":
                    obj_name = args.get("objectName")
                    result_text = call_unity_api("select", obj_name)
                else:
                    result_text = json.dumps({"status": "error", "message": f"Unknown tool: {tool_name}"})
                    is_error = True
                
                res = {
                    "jsonrpc": "2.0",
                    "id": req_id,
                    "result": {
                        "content": [
                            {
                                "type": "text",
                                "text": result_text
                            }
                        ],
                        "isError": is_error
                    }
                }
                sys.stdout.write(json.dumps(res) + "\n")
                sys.stdout.flush()
                
            else:
                # Handle unsupported method requests gracefully
                log(f"Unsupported method: {method}")
                res = {
                    "jsonrpc": "2.0",
                    "id": req_id,
                    "error": {
                        "code": -32601,
                        "message": f"Method not found: {method}"
                    }
                }
                sys.stdout.write(json.dumps(res) + "\n")
                sys.stdout.flush()
                
        except Exception as e:
            log(f"Fatal exception: {str(e)}")
            log(traceback.format_exc())
            # Don't break the loop, continue reading stdio
            continue

if __name__ == "__main__":
    main()
