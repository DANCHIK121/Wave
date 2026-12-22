package crc648d16e676755fb231;


public class ArtistViewHolder
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"";
		mono.android.Runtime.register ("Wave.Code.ArtistCode.ArtistViewHolder, Wave", ArtistViewHolder.class, __md_methods);
	}

	public ArtistViewHolder ()
	{
		super ();
		if (getClass () == ArtistViewHolder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.ArtistCode.ArtistViewHolder, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public ArtistViewHolder (android.widget.LinearLayout p0, android.widget.TextView p1, android.widget.TextView p2, android.widget.FrameLayout p3, crc648d16e676755fb231.AnimatedChevronView p4, android.widget.LinearLayout p5)
	{
		super ();
		if (getClass () == ArtistViewHolder.class) {
			mono.android.TypeManager.Activate ("Wave.Code.ArtistCode.ArtistViewHolder, Wave", "Android.Widget.LinearLayout, Mono.Android:Android.Widget.TextView, Mono.Android:Android.Widget.TextView, Mono.Android:Android.Widget.FrameLayout, Mono.Android:Wave.Code.ArtistCode.AnimatedChevronView, Wave:Android.Widget.LinearLayout, Mono.Android", this, new java.lang.Object[] { p0, p1, p2, p3, p4, p5 });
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
