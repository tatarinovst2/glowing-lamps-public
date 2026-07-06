using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Messages
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Messages/Messages Config")]
    public class MessagesConfig : ScriptableObject
    {
        [SerializeField] private List<Message> _messages;
        public List<Message> Messages => _messages;
    }
}