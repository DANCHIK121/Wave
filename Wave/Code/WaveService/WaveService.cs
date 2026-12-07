using Android.OS;
using Android.Content;

namespace Wave.Code.WaveService
{
    internal sealed class WaveServiceConnection : Java.Lang.Object, IServiceConnection
    {
        private readonly Action<WavePlaybackService?> _onChanged;
        public WaveServiceConnection(Action<WavePlaybackService?> onChanged) => _onChanged = onChanged;

        public void OnServiceConnected(ComponentName? name, IBinder? service)
        {
            _onChanged((service as WaveServiceBinder)?.Service);
        }

        public void OnServiceDisconnected(ComponentName? name)
        {
            _onChanged(null);
        }
    }
}
