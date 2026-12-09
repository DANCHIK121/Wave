source_filename = "compressed_assemblies.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android21"

%struct.CompressedAssemblyDescriptor = type {
	i32, 
	i1, 
	i32 
}

@compressed_assembly_count = dso_local local_unnamed_addr constant i32 35, align 4

@compressed_assembly_descriptors = dso_local local_unnamed_addr global [35 x %struct.CompressedAssemblyDescriptor] [
	%struct.CompressedAssemblyDescriptor {
		i32 2048, 
		i1 false, 
		i32 0
	},
	%struct.CompressedAssemblyDescriptor {
		i32 96768, 
		i1 false, 
		i32 2048
	},
	%struct.CompressedAssemblyDescriptor {
		i32 10867712, 
		i1 false, 
		i32 98816
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 10966528
	},
	%struct.CompressedAssemblyDescriptor {
		i32 15872, 
		i1 false, 
		i32 10974720
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 10990592
	},
	%struct.CompressedAssemblyDescriptor {
		i32 7168, 
		i1 false, 
		i32 11001856
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 11009024
	},
	%struct.CompressedAssemblyDescriptor {
		i32 46592, 
		i1 false, 
		i32 11020288
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 11066880
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 11075072
	},
	%struct.CompressedAssemblyDescriptor {
		i32 21504, 
		i1 false, 
		i32 11144192
	},
	%struct.CompressedAssemblyDescriptor {
		i32 50176, 
		i1 false, 
		i32 11165696
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 11215872
	},
	%struct.CompressedAssemblyDescriptor {
		i32 5120, 
		i1 false, 
		i32 11239936
	},
	%struct.CompressedAssemblyDescriptor {
		i32 12800, 
		i1 false, 
		i32 11245056
	},
	%struct.CompressedAssemblyDescriptor {
		i32 14336, 
		i1 false, 
		i32 11257856
	},
	%struct.CompressedAssemblyDescriptor {
		i32 372224, 
		i1 false, 
		i32 11272192
	},
	%struct.CompressedAssemblyDescriptor {
		i32 28160, 
		i1 false, 
		i32 11644416
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 11672576
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 11696640
	},
	%struct.CompressedAssemblyDescriptor {
		i32 149504, 
		i1 false, 
		i32 11765760
	},
	%struct.CompressedAssemblyDescriptor {
		i32 102912, 
		i1 false, 
		i32 11915264
	},
	%struct.CompressedAssemblyDescriptor {
		i32 2163200, 
		i1 false, 
		i32 12018176
	},
	%struct.CompressedAssemblyDescriptor {
		i32 68608, 
		i1 false, 
		i32 14181376
	},
	%struct.CompressedAssemblyDescriptor {
		i32 86016, 
		i1 false, 
		i32 14249984
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 14336000
	},
	%struct.CompressedAssemblyDescriptor {
		i32 93696, 
		i1 false, 
		i32 14340608
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 14434304
	},
	%struct.CompressedAssemblyDescriptor {
		i32 166400, 
		i1 false, 
		i32 14438912
	},
	%struct.CompressedAssemblyDescriptor {
		i32 67072, 
		i1 false, 
		i32 14605312
	},
	%struct.CompressedAssemblyDescriptor {
		i32 23552, 
		i1 false, 
		i32 14672384
	},
	%struct.CompressedAssemblyDescriptor {
		i32 183296, 
		i1 false, 
		i32 14695936
	},
	%struct.CompressedAssemblyDescriptor {
		i32 19968, 
		i1 false, 
		i32 14879232
	},
	%struct.CompressedAssemblyDescriptor {
		i32 840704, 
		i1 false, 
		i32 14899200
	}
], align 4

@uncompressed_assemblies_data_size = dso_local local_unnamed_addr constant i32 15739904, align 4

@uncompressed_assemblies_data_buffer = dso_local local_unnamed_addr global [15739904 x i8] zeroinitializer, align 1

!llvm.module.flags = !{!0, !1, !7, !8, !9, !10}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!".NET for Android release/11.0.1xx-rc2 @ 801f9ecbab5118b13d21cb52409e507ad4b2feb7"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
!7 = !{i32 1, !"branch-target-enforcement", i32 0}
!8 = !{i32 1, !"sign-return-address", i32 0}
!9 = !{i32 1, !"sign-return-address-all", i32 0}
!10 = !{i32 1, !"sign-return-address-with-bkey", i32 0}
