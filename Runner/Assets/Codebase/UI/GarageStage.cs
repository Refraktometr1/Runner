using UnityEngine;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    public sealed class GarageStage : MonoBehaviour
    {
        private Camera _camera;
        private RectTransform _landscape;
        private RectTransform _stand;
        private float _aspect;

        public static GarageStage Open(Camera camera)
        {
            var stage = new GameObject("Garage stage").AddComponent<GarageStage>();
            stage._camera = camera;
            stage._landscape = Panel(stage.transform,"Spring hills",-2);
            SpringKit.Picture(Fill(stage._landscape,"Backdrop"),"SpringHills");

            var stand = Panel(stage.transform,"Display stand",-1);
            stage._stand = stand;
            stand.localRotation = Quaternion.Euler(90,0,0);
            stand.sizeDelta = new Vector2(4.58f,4.58f);
            Fill(stand,"Podium").gameObject.AddComponent<GarageStand>().raycastTarget = false;
            return stage;
        }

        private static RectTransform Panel(Transform parent, string name, int order)
        {
            var frame = Box(parent,name,0,0,1,1);
            var canvas = frame.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = order;
            return frame;
        }

        public void Frame(Transform vehicle)
        {
            // Centre the stand on the bodywork, ignoring translucent ground shadows.
            var bounds = new Bounds(vehicle.position,Vector3.zero);
            foreach (var part in vehicle.GetComponentsInChildren<MeshRenderer>())
                if (part.sharedMaterial != null &&
                    part.sharedMaterial.renderQueue < (int)UnityEngine.Rendering.RenderQueue.Transparent)
                    bounds.Encapsulate(part.bounds);

            var center = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            var footprint = new Vector2(bounds.extents.x,bounds.extents.z);
            float scale = Mathf.Max(1f,footprint.magnitude/2.37f);
            _stand.position = center;
            _stand.localScale = Vector3.one * scale;
            var view = _camera.transform;
            view.position = center + new Vector3(-4.1f,3.025f,6.22f)*scale;
            view.LookAt(center + Vector3.up*(.957f*scale));
            view.Rotate(0,-13.1f,0,Space.World);
            FitView();
        }

        private void LateUpdate()
        {
            if (_camera != null && !Mathf.Approximately(_aspect,_camera.aspect)) FitView();
        }

        private void FitView()
        {
            _aspect = _camera.aspect;

            // Match the HUD's Expand scaling, keeping the whole car beside its details.
            float scale = Mathf.Max(1f,16f/9f/_aspect);
            float halfHeight = .344f*scale;
            _camera.fieldOfView = 2f*Mathf.Rad2Deg*Mathf.Atan(halfHeight);
            var view = _camera.transform;
            const float depth = 20f;
            _landscape.SetPositionAndRotation(view.position + view.forward*depth,view.rotation);
            _landscape.sizeDelta = 2.01f*depth*halfHeight*new Vector2(_aspect,1);
        }
    }
}
