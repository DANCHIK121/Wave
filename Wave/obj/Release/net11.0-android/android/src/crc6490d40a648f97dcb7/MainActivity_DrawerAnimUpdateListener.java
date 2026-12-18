package crc6490d40a648f97dcb7;


public class MainActivity_DrawerAnimUpdateListener
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.animation.ValueAnimator.AnimatorUpdateListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onAnimationUpdate:(Landroid/animation/ValueAnimator;)V:GetOnAnimationUpdate_Landroid_animation_ValueAnimator_Handler:Android.Animation.ValueAnimator+IAnimatorUpdateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n" +
			"";
		mono.android.Runtime.register ("Wave.MainActivity+DrawerAnimUpdateListener, Wave", MainActivity_DrawerAnimUpdateListener.class, __md_methods);
	}

	public MainActivity_DrawerAnimUpdateListener ()
	{
		super ();
		if (getClass () == MainActivity_DrawerAnimUpdateListener.class) {
			mono.android.TypeManager.Activate ("Wave.MainActivity+DrawerAnimUpdateListener, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public MainActivity_DrawerAnimUpdateListener (android.view.View p0, crc64fe227da975346f16.LiquidBackdropController p1)
	{
		super ();
		if (getClass () == MainActivity_DrawerAnimUpdateListener.class) {
			mono.android.TypeManager.Activate ("Wave.MainActivity+DrawerAnimUpdateListener, Wave", "Android.Views.View, Mono.Android:Wave.Code.LiquidBackdropController, Wave", this, new java.lang.Object[] { p0, p1 });
		}
	}

	public void onAnimationUpdate (android.animation.ValueAnimator p0)
	{
		n_onAnimationUpdate (p0);
	}

	private native void n_onAnimationUpdate (android.animation.ValueAnimator p0);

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
