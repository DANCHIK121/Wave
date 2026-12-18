package crc6490d40a648f97dcb7;


public class MainActivity_SettingsScrollListener
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.view.View.OnScrollChangeListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onScrollChange:(Landroid/view/View;IIII)V:GetOnScrollChange_Landroid_view_View_IIIIHandler:Android.Views.View+IOnScrollChangeListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n" +
			"";
		mono.android.Runtime.register ("Wave.MainActivity+SettingsScrollListener, Wave", MainActivity_SettingsScrollListener.class, __md_methods);
	}

	public MainActivity_SettingsScrollListener ()
	{
		super ();
		if (getClass () == MainActivity_SettingsScrollListener.class) {
			mono.android.TypeManager.Activate ("Wave.MainActivity+SettingsScrollListener, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public MainActivity_SettingsScrollListener (crc64fe227da975346f16.LiquidBackdropController p0)
	{
		super ();
		if (getClass () == MainActivity_SettingsScrollListener.class) {
			mono.android.TypeManager.Activate ("Wave.MainActivity+SettingsScrollListener, Wave", "Wave.Code.LiquidBackdropController, Wave", this, new java.lang.Object[] { p0 });
		}
	}

	public void onScrollChange (android.view.View p0, int p1, int p2, int p3, int p4)
	{
		n_onScrollChange (p0, p1, p2, p3, p4);
	}

	private native void n_onScrollChange (android.view.View p0, int p1, int p2, int p3, int p4);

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
