using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Common.Model.Template
{
    [Serializable]
    public struct TemplateKeyValuePair<K, V>
    {
        public K Key { get; set; }

        public V Value { get; set; }
    }
}
