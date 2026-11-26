using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.UnitsManager.Schema
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://Halliburton/UnitVariableSchema.xsd")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://Halliburton/UnitVariableSchema.xsd",
       IsNullable = false)]

    public partial class UnitVariableRelations
    {

        private UnitVariableMap[] _relationsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Map")]
        public UnitVariableMap[] Relations
        {
            get;
            set;
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://Halliburton/UnitVariableSchema.xsd")]
    public partial class UnitVariableMap
    {
        private string _variableField;

        private string _unitField;

        private string _displayName;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("variable")]
        public string Variable
        {
            get; set;
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute("unit")]
        public string Unit
        {
            get;
            set;
        }

      [System.Xml.Serialization.XmlAttributeAttribute("DisplayName")]
        public string DisplayName
        {
            get; set;

        }
    


    }
}
