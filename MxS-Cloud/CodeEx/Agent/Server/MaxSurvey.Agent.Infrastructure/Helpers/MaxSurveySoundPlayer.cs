using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
namespace MaxSurvey.Agent.Infrastructure.Helpers
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IMaxSurveySoundPlayer))]
    public class MaxSurveySoundPlayer : IMaxSurveySoundPlayer
    {
        private SoundPlayer _player;

        [ImportingConstructor]
        public MaxSurveySoundPlayer()
        {
            _player = new SoundPlayer();
        }
        public void PlayWavFile(string wavFileName)
        {
            try
            {
                _player.SoundLocation = wavFileName;
                _player.Play();
            }
            catch { }
        }
    }
}
