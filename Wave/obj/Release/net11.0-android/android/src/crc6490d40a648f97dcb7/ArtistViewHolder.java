package crc6490d40a648f97dcb7;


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
		mono.android.Runtime.register ("Wave.ArtistViewHolder, Wave", ArtistViewHolder.class, __md_methods);
	}

	public ArtistViewHolder ()
	{
		super ();
		if (getClass () == ArtistViewHolder.class) {
			mono.android.TypeManager.Activate ("Wave.ArtistViewHolder, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public ArtistViewHolder (android.widget.TextView p0, android.widget.TextView p1)
	{
		super ();
		if (getClass () == ArtistViewHolder.class) {
			mono.android.TypeManager.Activate ("Wave.ArtistViewHolder, Wave", "Android.Widget.TextView, Mono.Android:Android.Widget.TextView, Mono.Android", this, new java.lang.Object[] { p0, p1 });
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
