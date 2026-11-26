using Newtonsoft.Json;
using System.Reflection;
using MaxSurvey.Agent.Common.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Ex.Helpers;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.Serialization;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public abstract class DataModelBase : IDisposable
    {
        private static readonly Dictionary<string, HashSet<string>> IgnoreProperties = new Dictionary<string, HashSet<string>>();

        private static readonly Dictionary<string, List<PropertyInfo>> CollectionPropertiesWithState = new Dictionary<string, List<PropertyInfo>>();

        private string _createdBy;

        private string _lastEditedBy;

        private bool _isDeserializing = false;

        private MxSState _state;
        private string UserName = Dns.GetHostName().ToUpper();

        [JsonProperty]
        public string CreatedBy
        {
            get { return _createdBy; }
            set
            {
                if (value != null && !value.ToLower().Equals(_createdBy))
                    _createdBy = UserName;
                }
            }

        [JsonProperty]
        public DateTime CreatedTime { get; set; }

        //[IgnoreImportProperty]
        [JsonProperty]
        public string LastEditedBy
        {
            get { return _lastEditedBy; }
            set
            {
                if (value != null && !value.ToLower().Equals(_lastEditedBy))
                    _lastEditedBy = UserName;
                }
            }

        [IgnoreImportProperty]
        [JsonProperty]
        public DateTime LastEditedTime { get; set; }

        [JsonProperty]
        public Guid Id { get; set; }

        [NotMapped]
        [JsonProperty]
        public MxSState State
        {
            get { return _state; }
            set
            {
                //if we are in the middle of deserializing, then just set the state otherwise, run though the setstate method.
                if (_isDeserializing)
                {
                    _state = value;
                }
                else
                {
                    SetState(value);
                }
            }
        }

        protected DataModelBase()
        {
            Id = Guid.NewGuid();
            //the client code had extension methods to assign the CreatedTime time to UTC 
            CreatedTime = DateTime.UtcNow;
            LastEditedTime = DateTime.UtcNow;
            LastEditedBy = UserName;
            CreatedBy = UserName;
            State = MxSState.Added;
        }

        //[field: NonSerialized]
        //public event PropertyChangedEventHandler PropertyChanged;

        public void SetState(MxSState newState)
        {
            if (newState == MxSState.Modified)
            {
                _lastEditedBy = UserName;
                LastEditedTime = DateTime.UtcNow;
            }
            if (newState == MxSState.Added)
            {
                if (string.IsNullOrEmpty(CreatedBy))
                {
                    _createdBy = UserName;
                    CreatedTime = DateTime.UtcNow;
                }
                _lastEditedBy = UserName;
                LastEditedTime = DateTime.UtcNow;
            }
            if (_state == MxSState.Added)
            {
                switch (newState)
                {
                    case MxSState.Unchanged:
                    case MxSState.Deleted:
                        _state = newState;
                        break;
                }
            }
            else
            {
                _state = newState;
            }
        }

        public void UpdateUser(string email, bool isUpdateCreater = false)
        {
            if (isUpdateCreater)
            {
                CreatedBy = CreatedBy ?? email;
                CreatedTime = DateTime.UtcNow;
            }
            LastEditedBy = LastEditedBy ?? email;
            LastEditedTime = DateTime.UtcNow;
        }

        [OnDeserializing]
        void OnDeserializing(StreamingContext cts)
        {
            _isDeserializing = true;
        }

        [OnDeserialized]
        void OnDeserialized(StreamingContext cts)
        {
            _isDeserializing = false;
        }

        public void Dispose()
        {
            //Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
