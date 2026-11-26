using MaxSurvey.Agent.Common.Interfaces;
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
    [Export(typeof(IAudioPlayer))]
    public class AudioPlayer :IAudioPlayer
    {
        private IMaxSurveySoundPlayer _player;
        private readonly IUserSettings _userSettings;

        [ImportingConstructor]
        public AudioPlayer(IUserSettings userSettings , IMaxSurveySoundPlayer player)
        {
            _userSettings = userSettings;
            _player = player;
        }
        public void PlayWavFile()
        {
            Task.Factory.StartNew(() =>
            {
                _player.PlayWavFile(_userSettings.AudioFilePath);
            });
        }

    }
   
}
