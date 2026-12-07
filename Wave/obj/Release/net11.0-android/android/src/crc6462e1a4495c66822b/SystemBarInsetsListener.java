package crc6462e1a4495c66822b;


public class SystemBarInsetsListener
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.view.View.OnApplyWindowInsetsListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onApplyWindowInsets:(Landroid/view/View;Landroid/view/WindowInsets;)Landroid/view/WindowInsets;:GetOnApplyWindowInsets_Landroid_view_View_Landroid_view_WindowInsets_Handler:Android.Views.View+IOnApplyWindowInsetsListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n" +
			"";
		mono.android.Runtime.register ("Wave.Code.SystemBarCode.SystemBarInsetsListener, Wave", SystemBarInsetsListener.class, __md_methods);
	}

	public SystemBarInsetsListener ()
	{
		super ();
		if (getClass () == SystemBarInsetsListener.class) {
			mono.android.TypeManager.Activate ("Wave.Code.SystemBarCode.SystemBarInsetsListener, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public SystemBarInsetsListener (android.view.View p0, boolean p1, boolean p2, int p3, int p4)
	{
		super ();
		if (getClass () == SystemBarInsetsListener.class) {
			mono.android.TypeManager.Activate ("Wave.Code.SystemBarCode.SystemBarInsetsListener, Wave", "Android.Views.View, Mono.Android:System.Boolean, System.Private.CoreLib:System.Boolean, System.Private.CoreLib:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new java.lang.Object[] { p0, p1, p2, p3, p4 });
		}
	}

	public android.view.WindowInsets onApplyWindowInsets (android.view.View p0, android.view.WindowInsets p1)
	{
		return n_onApplyWindowInsets (p0, p1);
	}

	private native android.view.WindowInsets n_onApplyWindowInsets (android.view.View p0, android.view.WindowInsets p1);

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
