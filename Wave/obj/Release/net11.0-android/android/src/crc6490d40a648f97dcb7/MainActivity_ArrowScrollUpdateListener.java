package crc6490d40a648f97dcb7;


public class MainActivity_ArrowScrollUpdateListener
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
		mono.android.Runtime.register ("Wave.MainActivity+ArrowScrollUpdateListener, Wave", MainActivity_ArrowScrollUpdateListener.class, __md_methods);
	}

	public MainActivity_ArrowScrollUpdateListener ()
	{
		super ();
		if (getClass () == MainActivity_ArrowScrollUpdateListener.class) {
			mono.android.TypeManager.Activate ("Wave.MainActivity+ArrowScrollUpdateListener, Wave", "", this, new java.lang.Object[] {  });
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
