source_filename = "compressed_assemblies.x86_64.ll"
target datalayout = "e-m:e-p270:32:32-p271:32:32-p272:64:64-i64:64-f80:128-n8:16:32:64-S128"
target triple = "x86_64-unknown-linux-android21"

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
		i32 86016, 
		i1 false, 
		i32 2048
	},
	%struct.CompressedAssemblyDescriptor {
		i32 9269248, 
		i1 false, 
		i32 88064
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 9357312
	},
	%struct.CompressedAssemblyDescriptor {
		i32 15872, 
		i1 false, 
		i32 9365504
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 9381376
	},
	%struct.CompressedAssemblyDescriptor {
		i32 7168, 
		i1 false, 
		i32 9392640
	},
	%struct.CompressedAssemblyDescriptor {
		i32 11264, 
		i1 false, 
		i32 9399808
	},
	%struct.CompressedAssemblyDescriptor {
		i32 46592, 
		i1 false, 
		i32 9411072
	},
	%struct.CompressedAssemblyDescriptor {
		i32 8192, 
		i1 false, 
		i32 9457664
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 9465856
	},
	%struct.CompressedAssemblyDescriptor {
		i32 21504, 
		i1 false, 
		i32 9534976
	},
	%struct.CompressedAssemblyDescriptor {
		i32 50176, 
		i1 false, 
		i32 9556480
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 9606656
	},
	%struct.CompressedAssemblyDescriptor {
		i32 5120, 
		i1 false, 
		i32 9630720
	},
	%struct.CompressedAssemblyDescriptor {
		i32 12800, 
		i1 false, 
		i32 9635840
	},
	%struct.CompressedAssemblyDescriptor {
		i32 14336, 
		i1 false, 
		i32 9648640
	},
	%struct.CompressedAssemblyDescriptor {
		i32 372224, 
		i1 false, 
		i32 9662976
	},
	%struct.CompressedAssemblyDescriptor {
		i32 28160, 
		i1 false, 
		i32 10035200
	},
	%struct.CompressedAssemblyDescriptor {
		i32 24064, 
		i1 false, 
		i32 10063360
	},
	%struct.CompressedAssemblyDescriptor {
		i32 69120, 
		i1 false, 
		i32 10087424
	},
	%struct.CompressedAssemblyDescriptor {
		i32 149504, 
		i1 false, 
		i32 10156544
	},
	%struct.CompressedAssemblyDescriptor {
		i32 102912, 
		i1 false, 
		i32 10306048
	},
	%struct.CompressedAssemblyDescriptor {
		i32 2226176, 
		i1 false, 
		i32 10408960
	},
	%struct.CompressedAssemblyDescriptor {
		i32 68608, 
		i1 false, 
		i32 12635136
	},
	%struct.CompressedAssemblyDescriptor {
		i32 86016, 
		i1 false, 
		i32 12703744
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 12789760
	},
	%struct.CompressedAssemblyDescriptor {
		i32 94720, 
		i1 false, 
		i32 12794368
	},
	%struct.CompressedAssemblyDescriptor {
		i32 4608, 
		i1 false, 
		i32 12889088
	},
	%struct.CompressedAssemblyDescriptor {
		i32 166400, 
		i1 false, 
		i32 12893696
	},
	%struct.CompressedAssemblyDescriptor {
		i32 67072, 
		i1 false, 
		i32 13060096
	},
	%struct.CompressedAssemblyDescriptor {
		i32 23552, 
		i1 false, 
		i32 13127168
	},
	%struct.CompressedAssemblyDescriptor {
		i32 183296, 
		i1 false, 
		i32 13150720
	},
	%struct.CompressedAssemblyDescriptor {
		i32 19968, 
		i1 false, 
		i32 13334016
	},
	%struct.CompressedAssemblyDescriptor {
		i32 830976, 
		i1 false, 
		i32 13353984
	}
], align 16

@uncompressed_assemblies_data_size = dso_local local_unnamed_addr constant i32 14184960, align 4

@uncompressed_assemblies_data_buffer = dso_local local_unnamed_addr global [14184960 x i8] zeroinitializer, align 16

!llvm.module.flags = !{!0, !1}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!".NET for Android release/11.0.1xx-rc2 @ 801f9ecbab5118b13d21cb52409e507ad4b2feb7"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
