package crc6401c8198bfcb5b697;


public class TrackViewHolder
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"";
		mono.android.Runtime.register ("Wave.Code.TrackCode.TrackViewHolder, Wave", TrackViewHolder.class, __md_methods);
	}

	public TrackViewHolder ()
	{
		super ();
		if (getClass () == TrackViewHolder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.TrackCode.TrackViewHolder, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public TrackViewHolder (crc64fe227da975346f16.MiniSoundWaveView p0, android.widget.TextView p1, android.widget.TextView p2)
	{
		super ();
		if (getClass () == TrackViewHolder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.TrackCode.TrackViewHolder, Wave", "Wave.Code.MiniSoundWaveView, Wave:Android.Widget.TextView, Mono.Android:Android.Widget.TextView, Mono.Android", this, new java.lang.Object[] { p0, p1, p2 });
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
