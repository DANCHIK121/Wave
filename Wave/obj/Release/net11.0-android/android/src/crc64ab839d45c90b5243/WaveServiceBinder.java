package crc64ab839d45c90b5243;


public class WaveServiceBinder
	extends android.os.Binder
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"";
		mono.android.Runtime.register ("Wave.Code.WaveService.WaveServiceBinder, Wave", WaveServiceBinder.class, __md_methods);
	}

	public WaveServiceBinder ()
	{
		super ();
		if (getClass () == WaveServiceBinder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.WaveService.WaveServiceBinder, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public WaveServiceBinder (java.lang.String p0)
	{
		super (p0);
		if (getClass () == WaveServiceBinder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.WaveService.WaveServiceBinder, Wave", "System.String, System.Private.CoreLib", this, new java.lang.Object[] { p0 });
		}
	}

	public WaveServiceBinder (crc64ab839d45c90b5243.WavePlaybackService p0)
	{
		super ();
		if (getClass () == WaveServiceBinder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.WaveService.WaveServiceBinder, Wave", "Wave.Code.WaveService.WavePlaybackService, Wave", this, new java.lang.Object[] { p0 });
		}
	}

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
