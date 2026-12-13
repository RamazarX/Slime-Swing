using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SlimeSwing.Camera;
using SlimeSwing.Core;

namespace SlimeSwing.EditorTools
{
    public static class Stage1SceneBuilder
    {
        public static void BuildTestScene(string scenesFolder, GameObject playerPrefab, GameObject hookPrefab, GameObject platformPrefab, GameObject acidPrefab, GameObject portalPrefab)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.orthographic = false;
            cam.fieldOfView = 60f;
            camGo.transform.position = new Vector3(0f, 1f, -13f);
            var camCtrl = camGo.AddComponent<CameraController>();

            var gmGo = new GameObject("GameManager");
            gmGo.AddComponent<GameManager>();

            var startPlatform = (GameObject)PrefabUtility.InstantiatePrefab(platformPrefab);
            startPlatform.transform.position = new Vector3(0f, -1f, 0f);

            var finishPlatform = (GameObject)PrefabUtility.InstantiatePrefab(platformPrefab);
            finishPlatform.transform.position = new Vector3(30f, -1f, 0f);

            var portal = (GameObject)PrefabUtility.InstantiatePrefab(portalPrefab);
            portal.transform.position = new Vector3(30f, 1.2f, 0f);

            var acid = (GameObject)PrefabUtility.InstantiatePrefab(acidPrefab);
            acid.transform.position = new Vector3(15f, -7f, 0f);

            var hook1 = (GameObject)PrefabUtility.InstantiatePrefab(hookPrefab);
            hook1.transform.position = new Vector3(6f, 4f, 0f);

            var hook2 = (GameObject)PrefabUtility.InstantiatePrefab(hookPrefab);
            hook2.transform.position = new Vector3(14f, 5f, 0f);

            var hook3 = (GameObject)PrefabUtility.InstantiatePrefab(hookPrefab);
            hook3.transform.position = new Vector3(22f, 4f, 0f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = new Vector3(0f, 1.2f, 0f);

            camCtrl.SetTarget(player.transform, player.GetComponent<Rigidbody2D>());

            EditorSceneManager.SaveScene(scene, scenesFolder + "/MainScene.unity");
        }
    }
}
