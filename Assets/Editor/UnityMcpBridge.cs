using System;
using System.IO;
using System.Net;
using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A local HTTP bridge running in the Unity Editor that listens for JSON-RPC/API requests
/// on port 21025 and executes commands on Unity's main thread.
/// </summary>
[InitializeOnLoad]
public static class UnityMcpBridge
{
    private static HttpListener _listener;
    private const string Address = "http://localhost:21025/";

    static UnityMcpBridge()
    {
        StartServer();
    }

    private static void StartServer()
    {
        try
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add(Address);
            _listener.Start();
            _listener.BeginGetContext(OnRequestReceived, null);
            Debug.Log($"[MCP Bridge] Server started successfully on {Address}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[MCP Bridge] Failed to start HTTP server: {ex.Message}");
        }
    }

    private static void OnRequestReceived(IAsyncResult result)
    {
        if (_listener == null || !_listener.IsListening) return;

        HttpListenerContext context;
        try
        {
            context = _listener.EndGetContext(result);
        }
        catch (Exception)
        {
            return; // Listener stopped
        }

        // Listen for the next request immediately
        _listener.BeginGetContext(OnRequestReceived, null);

        HttpListenerRequest request = context.Request;
        HttpListenerResponse response = context.Response;

        string action = request.QueryString["action"];
        string queryParam = request.QueryString["param"];

        // Safety: Execute Unity APIs strictly on the Main Thread
        EditorApplication.delayCall += () =>
        {
            string responseText = ProcessAction(action, queryParam);
            SendResponse(response, responseText);
        };
    }

    private static string ProcessAction(string action, string param)
    {
        try
        {
            switch (action)
            {
                case "play":
                    EditorApplication.isPlaying = true;
                    return "{\"status\":\"success\",\"state\":\"playing\"}";

                case "stop":
                    EditorApplication.isPlaying = false;
                    return "{\"status\":\"success\",\"state\":\"stopped\"}";

                case "pause":
                    EditorApplication.isPaused = !EditorApplication.isPaused;
                    return $"{{\"status\":\"success\",\"paused\":{EditorApplication.isPaused.ToString().ToLower()}}}";

                case "hierarchy":
                    return GetHierarchyJson();

                case "details":
                    if (string.IsNullOrEmpty(param))
                    {
                        return "{\"status\":\"error\",\"message\":\"Missing 'param' for GameObject name\"}";
                    }
                    return GetGameObjectDetailsJson(param);

                case "select":
                    if (string.IsNullOrEmpty(param))
                    {
                        return "{\"status\":\"error\",\"message\":\"Missing 'param' for GameObject name\"}";
                    }
                    return SelectGameObject(param);

                default:
                    return "{\"status\":\"error\",\"message\":\"Unknown action requested\"}";
            }
        }
        catch (Exception ex)
        {
            return $"{{\"status\":\"error\",\"message\":\"Internal Error: {ex.Message.Replace("\"", "\\\"")}\"}}";
        }
    }

    private static string GetHierarchyJson()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        GameObject[] rootObjects = activeScene.GetRootGameObjects();

        List<string> objectNodes = new List<string>();
        foreach (GameObject obj in rootObjects)
        {
            objectNodes.Add(BuildHierarchyNode(obj));
        }

        return $"{{\"scene\":\"{activeScene.name}\",\"hierarchy\":[{string.Join(",", objectNodes)}]}}";
    }

    private static string BuildHierarchyNode(GameObject obj)
    {
        List<string> childNodes = new List<string>();
        for (int i = 0; i < obj.transform.childCount; i++)
        {
            childNodes.Add(BuildHierarchyNode(obj.transform.GetChild(i).gameObject));
        }

        string childrenStr = childNodes.Count > 0 ? $",\"children\":[{string.Join(",", childNodes)}]" : "";
        string activeStr = obj.activeSelf ? "true" : "false";

        return $"{{\"name\":\"{obj.name}\",\"active\":{activeStr}{childrenStr}}}";
    }

    private static string GetGameObjectDetailsJson(string name)
    {
        GameObject go = FindGameObjectByName(name);
        if (go == null)
        {
            return $"{{\"status\":\"error\",\"message\":\"GameObject '{name}' not found\"}}";
        }

        // Get Transform details
        Vector3 pos = go.transform.localPosition;
        Vector3 rot = go.transform.localEulerAngles;
        Vector3 scale = go.transform.localScale;

        string transformJson = $"{{\"position\":{{\"x\":{pos.x},\"y\":{pos.y},\"z\":{pos.z}}},\"rotation\":{{\"x\":{rot.x},\"y\":{rot.y},\"z\":{rot.z}}},\"scale\":{{\"x\":{scale.x},\"y\":{scale.y},\"z\":{scale.z}}}}}";

        // List Components
        Component[] components = go.GetComponents<Component>();
        List<string> componentNames = new List<string>();
        foreach (Component comp in components)
        {
            if (comp != null)
            {
                componentNames.Add($"\"{comp.GetType().Name}\"");
            }
        }

        string activeStr = go.activeSelf ? "true" : "false";

        return $"{{\"name\":\"{go.name}\",\"active\":{activeStr},\"tag\":\"{go.tag}\",\"layer\":\"{LayerMask.LayerToName(go.layer)}\",\"transform\":{transformJson},\"components\":[{string.Join(",", componentNames)}]}}";
    }

    private static string SelectGameObject(string name)
    {
        GameObject go = FindGameObjectByName(name);
        if (go == null)
        {
            return $"{{\"status\":\"error\",\"message\":\"GameObject '{name}' not found\"}}";
        }

        Selection.activeGameObject = go;
        EditorGUIUtility.PingObject(go);
        return $"{{\"status\":\"success\",\"selected\":\"{go.name}\"}}";
    }

    private static GameObject FindGameObjectByName(string name)
    {
        // 1. Search in active scene root and children
        Scene activeScene = SceneManager.GetActiveScene();
        GameObject[] rootObjects = activeScene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            GameObject found = FindRecursive(root, name);
            if (found != null) return found;
        }
        return null;
    }

    private static GameObject FindRecursive(GameObject parent, string name)
    {
        if (parent.name == name) return parent;

        for (int i = 0; i < parent.transform.childCount; i++)
        {
            GameObject found = FindRecursive(parent.transform.GetChild(i).gameObject, name);
            if (found != null) return found;
        }
        return null;
    }

    private static void SendResponse(HttpListenerResponse response, string responseText)
    {
        try
        {
            byte[] buffer = Encoding.UTF8.GetBytes(responseText);
            response.ContentLength64 = buffer.Length;
            response.ContentType = "application/json";
            response.Headers.Add("Access-Control-Allow-Origin", "*"); // Allow cross-origin testing

            using (Stream output = response.OutputStream)
            {
                output.Write(buffer, 0, buffer.Length);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[MCP Bridge] Error writing HTTP response: {ex.Message}");
        }
    }
}
