package crc648d16e676755fb231;


public class ArtistListAdapter_ActionClickListener
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.view.View.OnClickListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onClick:(Landroid/view/View;)V:GetOnClick_Landroid_view_View_Handler:Android.Views.View+IOnClickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n" +
			"";
		mono.android.Runtime.register ("Wave.Code.ArtistCode.ArtistListAdapter+ActionClickListener, Wave", ArtistListAdapter_ActionClickListener.class, __md_methods);
	}

	public ArtistListAdapter_ActionClickListener ()
	{
		super ();
		if (getClass () == ArtistListAdapter_ActionClickListener.class) {
			mono.android.TypeManager.Activate ("Wave.Code.ArtistCode.ArtistListAdapter+ActionClickListener, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public void onClick (android.view.View p0)
	{
		n_onClick (p0);
	}

	private native void n_onClick (android.view.View p0);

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
