package crc6401c8198bfcb5b697;


public class TrackListAdapter_RoundedRectOutlineProvider
	extends android.view.ViewOutlineProvider
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_getOutline:(Landroid/view/View;Landroid/graphics/Outline;)V:GetGetOutline_Landroid_view_View_Landroid_graphics_Outline_Handler\n" +
			"";
		mono.android.Runtime.register ("Wave.Code.TrackCode.TrackListAdapter+RoundedRectOutlineProvider, Wave", TrackListAdapter_RoundedRectOutlineProvider.class, __md_methods);
	}

	public TrackListAdapter_RoundedRectOutlineProvider ()
	{
		super ();
		if (getClass () == TrackListAdapter_RoundedRectOutlineProvider.class) {
			mono.android.TypeManager.Activate ("Wave.Code.TrackCode.TrackListAdapter+RoundedRectOutlineProvider, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public TrackListAdapter_RoundedRectOutlineProvider (float p0)
	{
		super ();
		if (getClass () == TrackListAdapter_RoundedRectOutlineProvider.class) {
			mono.android.TypeManager.Activate ("Wave.Code.TrackCode.TrackListAdapter+RoundedRectOutlineProvider, Wave", "System.Single, System.Private.CoreLib", this, new java.lang.Object[] { p0 });
		}
	}

	public void getOutline (android.view.View p0, android.graphics.Outline p1)
	{
		n_getOutline (p0, p1);
	}

	private native void n_getOutline (android.view.View p0, android.graphics.Outline p1);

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
