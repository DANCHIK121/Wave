package crc644a45753c92a01c60;


public class LiquidBackdropController
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.view.ViewTreeObserver.OnPreDrawListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onPreDraw:()Z:GetOnPreDrawHandler:Android.Views.ViewTreeObserver+IOnPreDrawListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n" +
			"";
		mono.android.Runtime.register ("Wave.Code.LiquidGlassCode.LiquidBackdropController, Wave", LiquidBackdropController.class, __md_methods);
	}

	public LiquidBackdropController ()
	{
		super ();
		if (getClass () == LiquidBackdropController.class) {
			mono.android.TypeManager.Activate ("Wave.Code.LiquidGlassCode.LiquidBackdropController, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public LiquidBackdropController (android.view.View p0, android.view.View p1, android.view.View p2, android.view.View p3, android.view.View p4, android.view.View p5, android.view.View p6)
	{
		super ();
		if (getClass () == LiquidBackdropController.class) {
			mono.android.TypeManager.Activate ("Wave.Code.LiquidGlassCode.LiquidBackdropController, Wave", "Android.Views.View, Mono.Android:Android.Views.View, Mono.Android:Android.Views.View, Mono.Android:Android.Views.View, Mono.Android:Android.Views.View, Mono.Android:Android.Views.View, Mono.Android:Android.Views.View, Mono.Android", this, new java.lang.Object[] { p0, p1, p2, p3, p4, p5, p6 });
		}
	}

	public boolean onPreDraw ()
	{
		return n_onPreDraw ();
	}

	private native boolean n_onPreDraw ();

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
