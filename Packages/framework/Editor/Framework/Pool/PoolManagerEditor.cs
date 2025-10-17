using Framework.Core.Editor;
using Framework.Pool;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Framework.Core.Pool.Editor
{
    [UnityEditor.CustomEditor(typeof(PoolManager))]
    public class PoolManagerEditor : UnityEditor.Editor
    {

        private PoolManager _poolManager;
        private VisualElement _rootElement;
        private VisualTreeAsset _visualTree;

        private void OnEnable()
        {
            string packagePath = Path.GetExecutingAssemblyPath();
            string viewPath = packagePath + "/Editor Resources/UI/Core/Pool/PoolManagerEditor.uxml";
            string stylePath = packagePath + "/Editor Resources/UI/Core/Pool/PoolManagerEditor.uss";

            _poolManager = (PoolManager)target;
            _rootElement = new VisualElement();
            _visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(viewPath);
            StyleSheet styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(stylePath);
            _rootElement.styleSheets.Add(styleSheet);

            _poolManager.OnGettingFromPool += UpdateListView;
            _poolManager.OnSendingBackToPool += UpdateListView;
            //EditorApplication.update += Update;
        }

        void OnDisable()
        {
            _poolManager.OnGettingFromPool -= UpdateListView;
            _poolManager.OnSendingBackToPool -= UpdateListView;
            //EditorApplication.update -= Update;
        }

        /*void Update()
        {
        }*/

        public override VisualElement CreateInspectorGUI()
        {
            _rootElement.Clear();

            // Drawing the default inspector
            //var defaultInspector = _rootElement.Q<IMGUIContainer>();
            var imDefaultProperty = new IMGUIContainer();
            imDefaultProperty.onGUIHandler = () => DrawDefaultInspector();
            _rootElement.Add(imDefaultProperty);

            _visualTree.CloneTree(_rootElement);

            UpdateListView();

            return _rootElement;
        }

        private void UpdateListView()
        {
            ScrollView listView = _rootElement.Q<ScrollView>("list-of-objects");
            listView.Clear();
            VisualElement oneLineTitle = new VisualElement();
            oneLineTitle.style.flexDirection = FlexDirection.Row;

            StyleLength styleLenght = new StyleLength(new Length(20f, LengthUnit.Percent));

            Label labelPreviewTitle = new Label($"Preview");
            labelPreviewTitle.style.flexBasis = styleLenght;
            labelPreviewTitle.style.unityTextAlign = TextAnchor.MiddleCenter;
            Label labelTypeTitle = new Label($"Type");
            labelTypeTitle.style.flexBasis = styleLenght;
            labelTypeTitle.style.unityTextAlign = TextAnchor.MiddleCenter;
            Label labelLivingTitle = new Label($"Living");
            labelLivingTitle.style.flexBasis = styleLenght;
            labelLivingTitle.style.unityTextAlign = TextAnchor.MiddleCenter;
            Label labelCachedTitle = new Label($"Cached");
            labelCachedTitle.style.flexBasis = styleLenght;
            labelCachedTitle.style.unityTextAlign = TextAnchor.MiddleCenter;
            Label labelTotalTitle = new Label($"Totat");
            labelTotalTitle.style.flexBasis = styleLenght;
            labelTotalTitle.style.unityTextAlign = TextAnchor.MiddleCenter;

            oneLineTitle.Add(labelPreviewTitle);
            oneLineTitle.Add(labelTypeTitle);
            oneLineTitle.Add(labelLivingTitle);
            oneLineTitle.Add(labelCachedTitle);
            oneLineTitle.Add(labelTotalTitle);

            oneLineTitle.style.borderBottomColor = new StyleColor(Color.grey);
            oneLineTitle.style.borderBottomWidth = 2f;

            listView.Add(oneLineTitle);

            foreach (string oneType in _poolManager.GetPooledObjectTypes())
            {
                int nbPooledOjects = _poolManager.GetPooledObjectsByType(oneType).Count;
                int nbOusideThePoolOjects = _poolManager.GetOutsideThePoolObjectsByType(oneType).Count;
                VisualElement oneLine = new VisualElement();   
                oneLine.style.flexDirection = FlexDirection.Row;

                Image preview = new Image();
                preview.style.flexBasis = styleLenght;
                preview.image = GetPrefabPreview(_poolManager.GetPrefab(oneType).gameObject);
                Label labelType = new Label($"{oneType}");
                labelType.style.flexBasis = styleLenght;
                labelType.style.unityTextAlign = TextAnchor.MiddleCenter;
                labelType.style.whiteSpace = WhiteSpace.Normal;
                Label labelLiving = new Label($"{nbOusideThePoolOjects}");
                labelLiving.style.flexBasis = styleLenght;
                labelLiving.style.unityTextAlign = TextAnchor.MiddleCenter;
                labelLiving.style.color = Color.green;
                Label labelCached = new Label($"{nbPooledOjects}");
                labelCached.style.flexBasis = styleLenght;
                labelCached.style.unityTextAlign = TextAnchor.MiddleCenter;
                labelCached.style.color = Color.cyan;
                Label labelTotal = new Label($"{nbOusideThePoolOjects + nbPooledOjects}");
                labelTotal.style.flexBasis = styleLenght;
                labelTotal.style.unityTextAlign = TextAnchor.MiddleCenter;

                oneLine.Add(preview);
                oneLine.Add(labelType);
                oneLine.Add(labelLiving);
                oneLine.Add(labelCached);
                oneLine.Add(labelTotal);

                oneLine.style.height = new StyleLength(new Length(30f, LengthUnit.Pixel));

                listView.Add(oneLine);
            }
        }

        static Texture2D GetPrefabPreview(GameObject prefab)
        {
            Texture2D assetPreview = AssetPreview.GetAssetPreview(prefab);
            return assetPreview;
        }

        /*
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (Application.isPlaying)
            {
                PoolManager poolManager = (PoolManager)target;
                foreach (string oneType in poolManager.GetPooledObjectTypes())
                {
                    int nbPooledOjects = poolManager.GetPooledObjectsByType(oneType).Count;
                    int nbOusideThePoolOjects = poolManager.GetOutsideThePoolObjectsByType(oneType).Count;
                    UnityEditor.EditorGUILayout.LabelField($"Type: {oneType} Living:{nbOusideThePoolOjects} Cached:{nbPooledOjects} Total:{nbOusideThePoolOjects + nbPooledOjects}");
                }
            }
        }*/
    }
}