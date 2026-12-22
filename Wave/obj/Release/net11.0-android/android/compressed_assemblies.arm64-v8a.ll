source_filename = "compressed_assemblies.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android21"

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
		i32 13544960, 
		i1 false, 
		i32 230912
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 13775872
	},
	%struct.CompressedAssemblyDescriptor {
		i32 15872, 
		i1 false, 
		i32 13784064
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 13799936
	},
	%struct.CompressedAssemblyDescriptor {
		i32 10752, 
		i1 false, 
		i32 13811200
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 13821952
	},
	%struct.CompressedAssemblyDescriptor {
		i32 46592, 
		i1 false, 
		i32 13833216
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 13879808
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 13888000
	},
	%struct.CompressedAssemblyDescriptor {
		i32 21504, 
		i1 false, 
		i32 13957120
	},
	%struct.CompressedAssemblyDescriptor {
		i32 50176, 
		i1 false, 
		i32 13978624
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 14028800
	},
	%struct.CompressedAssemblyDescriptor {
		i32 5120, 
		i1 false, 
		i32 14052864
	},
	%struct.CompressedAssemblyDescriptor {
		i32 12800, 
		i1 false, 
		i32 14057984
	},
	%struct.CompressedAssemblyDescriptor {
		i32 14336, 
		i1 false, 
		i32 14070784
	},
	%struct.CompressedAssemblyDescriptor {
		i32 374272, 
		i1 false, 
		i32 14085120
	},
	%struct.CompressedAssemblyDescriptor {
		i32 28160, 
		i1 false, 
		i32 14459392
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 14487552
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 14511616
	},
	%struct.CompressedAssemblyDescriptor {
		i32 149504, 
		i1 false, 
		i32 14580736
	},
	%struct.CompressedAssemblyDescriptor {
		i32 102912, 
		i1 false, 
		i32 14730240
	},
	%struct.CompressedAssemblyDescriptor {
		i32 2249216, 
		i1 false, 
		i32 14833152
	},
	%struct.CompressedAssemblyDescriptor {
		i32 68608, 
		i1 false, 
		i32 17082368
	},
	%struct.CompressedAssemblyDescriptor {
		i32 86016, 
		i1 false, 
		i32 17150976
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 17236992
	},
	%struct.CompressedAssemblyDescriptor {
		i32 93696, 
		i1 false, 
		i32 17241600
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 17335296
	},
	%struct.CompressedAssemblyDescriptor {
		i32 184320, 
		i1 false, 
		i32 17339904
	},
	%struct.CompressedAssemblyDescriptor {
		i32 26112, 
		i1 false, 
		i32 17524224
	},
	%struct.CompressedAssemblyDescriptor {
		i32 87040, 
		i1 false, 
		i32 17550336
	},
	%struct.CompressedAssemblyDescriptor {
		i32 328192, 
		i1 false, 
		i32 17637376
	},
	%struct.CompressedAssemblyDescriptor {
		i32 23552, 
		i1 false, 
		i32 17965568
	},
	%struct.CompressedAssemblyDescriptor {
		i32 184320, 
		i1 false, 
		i32 17989120
	},
	%struct.CompressedAssemblyDescriptor {
		i32 19968, 
		i1 false, 
		i32 18173440
	},
	%struct.CompressedAssemblyDescriptor {
		i32 1111552, 
		i1 false, 
		i32 18193408
	}
], align 4

@uncompressed_assemblies_data_size = dso_local local_unnamed_addr constant i32 19304960, align 4

@uncompressed_assemblies_data_buffer = dso_local local_unnamed_addr global [19304960 x i8] zeroinitializer, align 1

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
