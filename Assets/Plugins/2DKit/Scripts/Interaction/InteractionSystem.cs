using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;
using Kit.Controls;
using Kit.Dialogue;
using Kit.UI;
using Kit.Physics;
using Kit.Spatial;
using RBush;
using UnityEngine.Serialization;
using Debug = UnityEngine.Debug;

namespace Kit.Interaction
{
    internal class InteractableIdentifier
    {
        private readonly string _bindName;
        public string BindName => _bindName;

        private readonly string _key;
        public string Key => _key;

        private readonly BinderTrigger _binderTrigger;
        public BinderTrigger BinderTrigger => _binderTrigger;

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            return ((InteractableIdentifier)obj).Key == _key;
        }

        public override int GetHashCode()
        {
            return _key.GetHashCode();
        }

        public InteractableIdentifier(string key, string bindName, BinderTrigger binderTrigger)
        {
            _key = key;
            _bindName = bindName;
            _binderTrigger = binderTrigger;
        }

        public override string ToString()
        {
            return "InteractableIdentifier|" + " Key: " + _key + " BindName: " + _bindName + " BinderTrigger: " + _binderTrigger;
        }
    }

    internal class Interaction
    {
        private readonly KeyInteractableObjectScript _keyInteractableObjectScript;
        public KeyInteractableObjectScript KeyInteractableObjectScript => _keyInteractableObjectScript;

        private readonly InteractorScript _interactorScript;
        public InteractorScript InteractorScript => _interactorScript;

        public Interaction(KeyInteractableObjectScript keyInteractableObjectScript, InteractorScript interactorScript)
        {
            _keyInteractableObjectScript = keyInteractableObjectScript;
            _interactorScript = interactorScript;
        }

        public override string ToString()
        {
            return "Interaction|" + " KeyInteractableObjectScript: " + _keyInteractableObjectScript + " InteractorScript: " + _interactorScript;
        }
    }

    public class InteractionSystem : MonoBehaviour
    {
        private static InteractionSystem _instance;
        public static InteractionSystem Instance => _instance;

        private HashSet<KeyInteractableObjectScript> _previousInteractingInteractableObjectScripts = new();
        private HashSet<KeyInteractableObjectScript> _interactingInteractableObjectScripts = new();

        [SerializeField]
        private LayerMask _interactionBlockLayerMask;
        public LayerMask InteractionBlockLayerMask => _interactionBlockLayerMask;
        [SerializeField]
        private bool _debug;

        private List<Bind> _bindsWithUpQuickForced = new();
        public List<Bind> BindsWithUpQuickForced => _bindsWithUpQuickForced;

        private RBush<KeyInteractableObjectScript> _rTree = new();
        private SpatialGrid<KeyInteractableObjectScript> _spatialGrid;
        public SpatialGrid<KeyInteractableObjectScript> SpatialGrid => _spatialGrid;

        [FormerlySerializedAs("_nonOptimizedSpatialGridCenter")]
        [SerializeField]
        private Vector2 _spatialGridCenter = new(0f, 0f);
        [FormerlySerializedAs("_nonOptimizedSpatialGridSize")]
        [SerializeField]
        private Vector2 _spatialGridSize = new(100f, 100f);
        [FormerlySerializedAs("_nonOptimizedSpatialGridCellSize")]
        [SerializeField]
        private float _spatialGridCellSize = 5f;

        private bool _firstFrame = true;
        public bool FirstFrame => _firstFrame;

        private void Awake()
        {
            _instance = this;

            _spatialGrid = new SpatialGrid<KeyInteractableObjectScript>(_spatialGridSize.x,
                _spatialGridSize.y, _spatialGridCellSize, _spatialGridCenter);
        }

        private void Start()
        {
            _rTree.BulkLoad(KeyInteractableObjectScript.RTreeOptimized);
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        private List<KeyInteractableObjectScript> _rTreeObjectsNearby = new();
        private HashSet<KeyInteractableObjectScript> _interactableObjects = new();

        private void InteractWithInteractableObjects()
        {
            if (InteractorScript.Instance == null)
            {
                Debug.LogError("InteractorScript not found!");
                return;
            }

            _bindsWithUpQuickForced.Clear();

            Dictionary<InteractableIdentifier, List<Interaction>> interactablesDictionary =
                new Dictionary<InteractableIdentifier, List<Interaction>>();

            // Stopwatch stopwatch = new Stopwatch();
            // stopwatch.Start();
            _interactableObjects.Clear();

            _rTreeObjectsNearby.Clear();
            _rTree.SearchNonAlloc(new Envelope(InteractorScript.Instance.transform.position.x,
                    InteractorScript.Instance.transform.position.y), _rTreeObjectsNearby);
            List<KeyInteractableObjectScript> spatialGridObjectsNearby = _spatialGrid.QueryPoint(
                InteractorScript.Instance.transform.position);

            // if (_firstFrame && _debug)
            if (_debug)
            {
                // Report about how many objects are of each category and how many objects are nearby
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("---INTERACTIVITY OPTIMIZATION REPORT---");
                sb.AppendLine("RTree objects nearby: " + _rTreeObjectsNearby.Count);
                sb.AppendLine("All RTree objects from KeyInteractableObjectScript: " + _rTree.Count);
                sb.AppendLine("Spatial grid objects nearby: " + spatialGridObjectsNearby.Count);
                sb.AppendLine("All Spatial grid objects: " + _spatialGrid.Count);
                sb.AppendLine("Total objects nearby: " + _interactableObjects.Count);
                sb.AppendLine("All non-optimized objects: " + KeyInteractableObjectScript.ActiveNonOptimized.Count);

                sb.AppendLine("Propositions for optimization: ");
                List<KeyInteractableObjectScript> allObjects = new List<KeyInteractableObjectScript>();
                allObjects.AddRange(KeyInteractableObjectScript.RTreeOptimized);
                allObjects.AddRange(_spatialGrid.QueryAll());
                allObjects.AddRange(KeyInteractableObjectScript.ActiveNonOptimized);

                foreach (KeyInteractableObjectScript keyInteractableObjectScript in allObjects)
                {
                    InteractivityOptimizationType proposedOptimizationType =
                        keyInteractableObjectScript.GetProposedOptimizationType();

                    if (proposedOptimizationType != keyInteractableObjectScript.InteractivityOptimizationType)
                    {
                        sb.AppendLine(keyInteractableObjectScript.gameObject.name + " – Proposed optimization type: " + proposedOptimizationType +
                                      " Current optimization type: " + keyInteractableObjectScript.InteractivityOptimizationType);
                    }
                }

                Debug.Log(sb.ToString());
            }

            _interactableObjects.UnionWith(_rTreeObjectsNearby);
            _interactableObjects.UnionWith(spatialGridObjectsNearby);
            _interactableObjects.UnionWith(KeyInteractableObjectScript.ActiveNonOptimized);

            foreach (KeyInteractableObjectScript interactableObjectScript in _interactableObjects)
            {
                if (interactableObjectScript == null)
                {
                    Debug.LogError("InteractableObjectScript of type " +
                                   interactableObjectScript.GetType() + " is null! " +
                                      "Please check if the object is destroyed or not assigned properly.");
                    continue;
                }

                Vector2 objectPosition = interactableObjectScript.transform.position;
                Vector2 interactorPosition = InteractorScript.Instance.transform.position;

                // Distance-based check
                // The y check would filter most of the objects in the fastest way

                float yUpMax = objectPosition.y + interactableObjectScript.YUpMax;
                float yDownMax = objectPosition.y - interactableObjectScript.YDownMax;

                if (interactorPosition.y > yUpMax || interactorPosition.y < yDownMax)
                {
                    continue;
                }

                //

                float xRightMax = objectPosition.x + interactableObjectScript.XRightMax;
                float xLeftMax = objectPosition.x - interactableObjectScript.XLeftMax;

                if (interactableObjectScript.ShouldUpdateXMaxDirection &&
                    interactableObjectScript.transform.lossyScale.x < 0f)
                {
                    xRightMax = objectPosition.x + interactableObjectScript.XLeftMax;
                    xLeftMax = objectPosition.x - interactableObjectScript.XRightMax;
                }

                if (interactorPosition.x > xRightMax || interactorPosition.x < xLeftMax)
                {
                    continue;
                }

                // Interactivity check

                if (interactableObjectScript.IsNonInteractable())
                {
                    continue;
                }

                if (interactableObjectScript.IsInteractivityBlocked())
                {
                    continue;
                }

                if (interactableObjectScript.gameObject == InteractorScript.Instance.gameObject)
                {
                    continue;
                }

                if (PhysicsFunctions.IsVisibilityBlocked(interactorPosition, objectPosition,
                        _interactionBlockLayerMask, new List<GameObject> {interactableObjectScript.gameObject}))
                {
                    continue;
                }

                if (interactableObjectScript.Bind == null)
                {
                    Debug.LogError($"InteractableObjectScript.Bind is null for " +
                                   $"{interactableObjectScript.gameObject.name}!");
                    continue;
                }

                if (String.IsNullOrEmpty(interactableObjectScript.Bind.BindName))
                {
                    Debug.LogError($"InteractableObjectScript.Bind.BindName is null or empty for " +
                                   $"{interactableObjectScript.gameObject.name}!");
                    continue;
                }

                InteractableIdentifier interactableIdentifier = new InteractableIdentifier(
                    interactableObjectScript.Bind.BindName +
                    interactableObjectScript.HelperScript.ShouldShowHoldSign.ToString(),
                    interactableObjectScript.Bind.BindName, interactableObjectScript.BinderTrigger);

                Interaction interaction = new Interaction(interactableObjectScript, InteractorScript.Instance);

                if (interactablesDictionary.ContainsKey(interactableIdentifier))
                {
                    interactablesDictionary[interactableIdentifier].Add(interaction);
                }
                else
                {
                    List<Interaction> newList = new List<Interaction>();
                    newList.Add(interaction);

                    interactablesDictionary[interactableIdentifier] = newList;
                }

                if (interactableObjectScript.HelperScript.ShouldShowHoldSign)
                {
                    _bindsWithUpQuickForced.Add(interactableObjectScript.Bind);
                }
            }
            // stopwatch.Stop();
            // Debug.Log("InteractWithInteractableObjects took: " + stopwatch.ElapsedTicks + " ticks for " + KeyInteractableObjectScript.Active.Count + " interactable objects ouf of " + KeyInteractableObjectScript.All.Count + " total objects.");

            if (_debug)
            {
                foreach (KeyValuePair<InteractableIdentifier, List<Interaction>> keyValuePair in interactablesDictionary)
                {
                    StringBuilder stringBuilder = new StringBuilder();

                    stringBuilder.Append("Key: " + keyValuePair.Key + " Interactions: ");
                    foreach (Interaction interaction in keyValuePair.Value)
                    {
                        stringBuilder.Append("\n" + interaction + " ");
                    }

                    Debug.Log(stringBuilder.ToString());
                }
            }

            foreach (List<Interaction> interactions in interactablesDictionary.Values)
            {
                try
                {
                    FindAndInteractWithTheClosest(interactions);
                }
                catch (System.Exception e)
                {
                    Debug.LogError(e.ToString());
                }
            }
        }

        private void FindAndInteractWithTheClosest(List<Interaction> interactions)
        {
            if (interactions.Count == 0)
            {
                return;
            }

            Interaction closestInteraction = interactions[0];
            float closestDistance = float.MaxValue;

            foreach (Interaction interaction in interactions)
            {
                // TODO: Decide if this is the best way to choose the closest interactable object
                float distance = Mathf.Abs(interaction.InteractorScript.transform.position.x -
                                           interaction.KeyInteractableObjectScript.transform.position.x) +
                                 Mathf.Abs(interaction.InteractorScript.transform.position.y -
                                           interaction.KeyInteractableObjectScript.transform.position.y) * 0.1f -
                                 interaction.KeyInteractableObjectScript.PriorityBonus;

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteraction = interaction;
                }
            }

            closestInteraction.KeyInteractableObjectScript.SetHelperMode(HelperMode.Hidden);
            closestInteraction.KeyInteractableObjectScript.Interact(closestInteraction.InteractorScript);

            _interactingInteractableObjectScripts.Add(closestInteraction.KeyInteractableObjectScript);

            // DEBUG SECTION
            if (_debug)
            {
                Debug.Log("Closest Interaction: " + closestInteraction);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Other Interactions: ");
                foreach (Interaction interaction in interactions)
                {
                    if (interaction != closestInteraction)
                    {
                        sb.AppendLine(interaction.ToString());
                    }
                }
    
                Debug.Log(sb.ToString());
            }
        }

        private void Update()
        {
            InteractWithInteractableObjects();
        }

        private void LateUpdate()
        {
            HashSet<KeyInteractableObjectScript> interactableObjectsToRemove = new(_previousInteractingInteractableObjectScripts);
            interactableObjectsToRemove.ExceptWith(_interactingInteractableObjectScripts);

            foreach (KeyInteractableObjectScript interactableObjectToRemove in
                     interactableObjectsToRemove)
            {
                interactableObjectToRemove.OnInteractableAreaLeave();
            }

            HashSet<KeyInteractableObjectScript> interactableObjectsToAdd = new(_interactingInteractableObjectScripts);
            interactableObjectsToAdd.ExceptWith(_previousInteractingInteractableObjectScripts);

            foreach (KeyInteractableObjectScript interactableObjectToAdd in
                     interactableObjectsToAdd)
            {
                interactableObjectToAdd.OnInteractableAreaEnter();
            }

            _previousInteractingInteractableObjectScripts =
                new HashSet<KeyInteractableObjectScript>(_interactingInteractableObjectScripts);
            _interactingInteractableObjectScripts.Clear();

            if (_firstFrame)
            {
                _firstFrame = false;
            }
        }
    }
}
