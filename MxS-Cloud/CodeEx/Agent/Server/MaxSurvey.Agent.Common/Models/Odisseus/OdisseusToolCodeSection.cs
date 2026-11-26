using Newtonsoft.Json;
using System.Runtime.Serialization;
using MaxSurvey.Agent.Common.Constants;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace MaxSurvey.Agent.Common.Models.Odisseus
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class OdisseusToolCodeSection : DataModelBase
    {
        #region Private Members

        private double _endDepth;
        private OdisseusToolCodeParams _odisseusToolCodeParams;
        private string _toolCodeName;
        private Guid _odisseusToolCodeParamsId = Guid.Empty;
        private bool _showEnd;
        private double _previousWpEndDepth;

        #endregion

        public OdisseusToolCodeSection()
        { }

        #region  Constructor
        public OdisseusToolCodeSection(OdisseusToolCodeSection odisseusToolCodeSectionToCopy) : this()
        {
            Customer = odisseusToolCodeSectionToCopy.Customer;
            StartDepth = odisseusToolCodeSectionToCopy.StartDepth;
            EndDepth = odisseusToolCodeSectionToCopy.EndDepth;
            OdisseusToolCodeParams = odisseusToolCodeSectionToCopy.OdisseusToolCodeParams;
            ToolCodeName = odisseusToolCodeSectionToCopy.ToolCodeName;
            OdisseusToolCodeParamsId = odisseusToolCodeSectionToCopy.OdisseusToolCodeParamsId;
        }
        #endregion

        #region Public Methods 

        [JsonProperty]
        public Guid WellId { get; set; }

        [JsonProperty]
        public OdisseusToolCodeParams OdisseusToolCodeParams
        {
            get { return _odisseusToolCodeParams; }
            set
            {
                if (value != _odisseusToolCodeParams)
                {
                    _odisseusToolCodeParams = value;
                    if (_odisseusToolCodeParams != null)
                    {
                        _toolCodeName = _odisseusToolCodeParams.ToolCodeName;
                        _odisseusToolCodeParamsId = _odisseusToolCodeParams.Id;
                    }
                }
            }
        }


        [NotMapped]
        [JsonProperty]
        public bool IsStartDepthValid { get; set; }

        [NotMapped]
        [JsonProperty]
        public bool IsEndDepthValid { get; set; }

        //[NotMapped]
        //[JsonProperty]
        //public bool ShowEnd
        //{
        //    get { return _showEnd; }
        //    set
        //    {
        //        if (_showEnd != value)
        //        {
        //            _showEnd = value;
        //            if (_showEnd)
        //            {
        //                EndDepth = MxSConstant.MaximumDepth;
        //            }
        //            else
        //            {
        //                if (PreviousWpEndDepth != 0)
        //                    EndDepth = PreviousWpEndDepth;
        //            }
                    
        //        }
        //    }
        //}

        [JsonProperty]
        public string ToolCodeName { get; set; }

        [JsonProperty]
        public Guid OdisseusToolCodeParamsId { get; set; }

        [JsonProperty]
        public Well Well { get; set; }

        [JsonProperty]
        public double StartDepth { get; set; }

        [JsonProperty]
        public double EndDepth
        {
            get { return _endDepth; }
            set
            {
                if (_endDepth != value)
                {
                    DecideBeforeSetEndDepth(value);
                    _endDepth = value;
                }
            }
        }


        //TODO:Kiran P:Need to review
        [NotMapped]
        [JsonProperty]
        public bool ShowEnd
        {
            get
            {
                DecideBeforeSetEndDepth(_endDepth);
                return _showEnd;
            }
            set
            {
                if (_showEnd != value)
                {
                    _showEnd = value;
                    if (_showEnd)
                    {
                        EndDepth = MxSConstant.MaximumDepth;
                    }
                    else
                    {
                        if (_previousWpEndDepth != 0)
                            EndDepth = _previousWpEndDepth;
                    }
                }
            }
        }
        public void DecideBeforeSetEndDepth(double value)
        {
            _showEnd = value == MxSConstant.MaximumDepth;
            if (_endDepth != MxSConstant.MaximumDepth && _endDepth != 0)
            {
                _previousWpEndDepth = _endDepth;
            }
        }


        [JsonProperty]
        public string Customer { get; set; }

        [NotMapped]
        [JsonProperty]
        public bool IsEndDepthEnabled { get; set; }

        // TODO: Sandeep - Related To Satate

        //public override void ResetState()
        //{
        //    base.ResetState();
        //    if (OdisseusToolCodeParams != null)
        //    {
        //        OdisseusToolCodeParams.ResetState();
        //    }
        //}
        #endregion
    }
}
