package crc6401c8198bfcb5b697;


public class TrackViewHolder_RowAnimUpdateListener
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
		mono.android.Runtime.register ("Wave.Code.TrackCode.TrackViewHolder+RowAnimUpdateListener, Wave", TrackViewHolder_RowAnimUpdateListener.class, __md_methods);
	}

	public TrackViewHolder_RowAnimUpdateListener ()
	{
		super ();
		if (getClass () == TrackViewHolder_RowAnimUpdateListener.class) {
			mono.android.TypeManager.Activate ("Wave.Code.TrackCode.TrackViewHolder+RowAnimUpdateListener, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public TrackViewHolder_RowAnimUpdateListener (crc6401c8198bfcb5b697.TrackViewHolder p0, crc64fe227da975346f16.LiquidBackdropController p1)
	{
		super ();
		if (getClass () == TrackViewHolder_RowAnimUpdateListener.class) {
			mono.android.TypeManager.Activate ("Wave.Code.TrackCode.TrackViewHolder+RowAnimUpdateListener, Wave", "Wave.Code.TrackCode.TrackViewHolder, Wave:Wave.Code.LiquidBackdropController, Wave", this, new java.lang.Object[] { p0, p1 });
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
