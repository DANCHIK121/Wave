package crc64ab839d45c90b5243;


public class WaveMediaSessionCallback
	extends android.media.session.MediaSession.Callback
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onPlay:()V:GetOnPlayHandler\n" +
			"n_onPause:()V:GetOnPauseHandler\n" +
			"n_onSkipToNext:()V:GetOnSkipToNextHandler\n" +
			"n_onSkipToPrevious:()V:GetOnSkipToPreviousHandler\n" +
			"n_onSeekTo:(J)V:GetOnSeekTo_JHandler\n" +
			"n_onStop:()V:GetOnStopHandler\n" +
			"";
		mono.android.Runtime.register ("Wave.Code.WaveService.WaveMediaSessionCallback, Wave", WaveMediaSessionCallback.class, __md_methods);
	}

	public WaveMediaSessionCallback ()
	{
		super ();
		if (getClass () == WaveMediaSessionCallback.class) {
			mono.android.TypeManager.Activate ("Wave.Code.WaveService.WaveMediaSessionCallback, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public WaveMediaSessionCallback (crc64ab839d45c90b5243.WavePlaybackService p0)
	{
		super ();
		if (getClass () == WaveMediaSessionCallback.class) {
			mono.android.TypeManager.Activate ("Wave.Code.WaveService.WaveMediaSessionCallback, Wave", "Wave.Code.WaveService.WavePlaybackService, Wave", this, new java.lang.Object[] { p0 });
		}
	}

	public void onPlay ()
	{
		n_onPlay ();
	}

	private native void n_onPlay ();

	public void onPause ()
	{
		n_onPause ();
	}

	private native void n_onPause ();

	public void onSkipToNext ()
	{
		n_onSkipToNext ();
	}

	private native void n_onSkipToNext ();

	public void onSkipToPrevious ()
	{
		n_onSkipToPrevious ();
	}

	private native void n_onSkipToPrevious ();

	public void onSeekTo (long p0)
	{
		n_onSeekTo (p0);
	}

	private native void n_onSeekTo (long p0);

	public void onStop ()
	{
		n_onStop ();
	}

	private native void n_onStop ();

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
