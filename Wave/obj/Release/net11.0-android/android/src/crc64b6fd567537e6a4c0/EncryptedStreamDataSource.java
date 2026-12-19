package crc64b6fd567537e6a4c0;


public class EncryptedStreamDataSource
	extends android.media.MediaDataSource
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_getSize:()J:GetGetSizeHandler\n" +
			"n_readAt:(J[BII)I:GetReadAt_JarrayBIIHandler\n" +
			"n_close:()V:GetCloseHandler\n" +
			"";
		mono.android.Runtime.register ("Wave.Code.Crypto.EncryptedStreamDataSource, Wave", EncryptedStreamDataSource.class, __md_methods);
	}

	public EncryptedStreamDataSource ()
	{
		super ();
		if (getClass () == EncryptedStreamDataSource.class) {
			mono.android.TypeManager.Activate ("Wave.Code.Crypto.EncryptedStreamDataSource, Wave", "", this, new java.lang.Object[] {  });
		}
	}

	public long getSize ()
	{
		return n_getSize ();
	}

	private native long n_getSize ();

	public int readAt (long p0, byte[] p1, int p2, int p3)
	{
		return n_readAt (p0, p1, p2, p3);
	}

	private native int n_readAt (long p0, byte[] p1, int p2, int p3);

	public void close ()
	{
		n_close ();
	}

	private native void n_close ();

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
