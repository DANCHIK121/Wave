source_filename = "compressed_assemblies.x86_64.ll"
target datalayout = "e-m:e-p270:32:32-p271:32:32-p272:64:64-i64:64-f80:128-n8:16:32:64-S128"
target triple = "x86_64-unknown-linux-android21"

%struct.CompressedAssemblyDescriptor = type {
	i32, 
	i1, 
	i32 
}

@compressed_assembly_count = dso_local local_unnamed_addr constant i32 37, align 4

@compressed_assembly_descriptors = dso_local local_unnamed_addr global [37 x %struct.CompressedAssemblyDescriptor] [
	%struct.CompressedAssemblyDescriptor {
		i32 2048, 
		i1 false, 
		i32 0
	},
	%struct.CompressedAssemblyDescriptor {
		i32 228864, 
		i1 false, 
		i32 2048
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11680768, 
		i1 false, 
		i32 230912
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 11911680
	},
	%struct.CompressedAssemblyDescriptor {
		i32 15872, 
		i1 false, 
		i32 11919872
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 11935744
	},
	%struct.CompressedAssemblyDescriptor {
		i32 10752, 
		i1 false, 
		i32 11947008
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 11957760
	},
	%struct.CompressedAssemblyDescriptor {
		i32 46592, 
		i1 false, 
		i32 11969024
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 12015616
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 12023808
	},
	%struct.CompressedAssemblyDescriptor {
		i32 21504, 
		i1 false, 
		i32 12092928
	},
	%struct.CompressedAssemblyDescriptor {
		i32 50176, 
		i1 false, 
		i32 12114432
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 12164608
	},
	%struct.CompressedAssemblyDescriptor {
		i32 5120, 
		i1 false, 
		i32 12188672
	},
	%struct.CompressedAssemblyDescriptor {
		i32 12800, 
		i1 false, 
		i32 12193792
	},
	%struct.CompressedAssemblyDescriptor {
		i32 14336, 
		i1 false, 
		i32 12206592
	},
	%struct.CompressedAssemblyDescriptor {
		i32 374272, 
		i1 false, 
		i32 12220928
	},
	%struct.CompressedAssemblyDescriptor {
		i32 28160, 
		i1 false, 
		i32 12595200
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 12623360
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 12647424
	},
	%struct.CompressedAssemblyDescriptor {
		i32 149504, 
		i1 false, 
		i32 12716544
	},
	%struct.CompressedAssemblyDescriptor {
		i32 102912, 
		i1 false, 
		i32 12866048
	},
	%struct.CompressedAssemblyDescriptor {
		i32 2318336, 
		i1 false, 
		i32 12968960
	},
	%struct.CompressedAssemblyDescriptor {
		i32 68608, 
		i1 false, 
		i32 15287296
	},
	%struct.CompressedAssemblyDescriptor {
		i32 86016, 
		i1 false, 
		i32 15355904
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 15441920
	},
	%struct.CompressedAssemblyDescriptor {
		i32 94720, 
		i1 false, 
		i32 15446528
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 15541248
	},
	%struct.CompressedAssemblyDescriptor {
		i32 184320, 
		i1 false, 
		i32 15545856
	},
	%struct.CompressedAssemblyDescriptor {
		i32 26112, 
		i1 false, 
		i32 15730176
	},
	%struct.CompressedAssemblyDescriptor {
		i32 87040, 
		i1 false, 
		i32 15756288
	},
	%struct.CompressedAssemblyDescriptor {
		i32 328192, 
		i1 false, 
		i32 15843328
	},
	%struct.CompressedAssemblyDescriptor {
		i32 23552, 
		i1 false, 
		i32 16171520
	},
	%struct.CompressedAssemblyDescriptor {
		i32 184320, 
		i1 false, 
		i32 16195072
	},
	%struct.CompressedAssemblyDescriptor {
		i32 19968, 
		i1 false, 
		i32 16379392
	},
	%struct.CompressedAssemblyDescriptor {
		i32 1111552, 
		i1 false, 
		i32 16399360
	}
], align 16

@uncompressed_assemblies_data_size = dso_local local_unnamed_addr constant i32 17510912, align 4

@uncompressed_assemblies_data_buffer = dso_local local_unnamed_addr global [17510912 x i8] zeroinitializer, align 16

!llvm.module.flags = !{!0, !1}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!".NET for Android release/11.0.1xx-rc2 @ 801f9ecbab5118b13d21cb52409e507ad4b2feb7"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
