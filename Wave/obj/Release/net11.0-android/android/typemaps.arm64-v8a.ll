source_filename = "typemaps.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android21"

%struct.TypeMapJava = type {
	i32, 
	i32, 
	i32, 
	i32, 
	i32, 
	i32 
}

%struct.TypeMapModule = type {
	[16 x i8], 
	i32, 
	i32, 
	i32, 
	i32, 
	i32, 
	i32 
}

%struct.TypeMapModuleEntry = type {
	i32, 
	i32, 
	i32, 
	i32 
}

@managed_to_java_map_module_count = dso_local local_unnamed_addr constant i32 3, align 4

@java_type_count = dso_local local_unnamed_addr constant i32 252, align 4

@managed_to_java_map = dso_local local_unnamed_addr global [3 x %struct.TypeMapModule] [
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0x34, i8 u0x71, i8 u0x9d, i8 u0x68, i8 u0xb1, i8 u0xf7, i8 u0xd4, i8 u0x4f, i8 u0xb4, i8 u0xc9, i8 u0xd1, i8 u0x68, i8 u0xc7, i8 u0x4e, i8 u0xc6, i8 u0x32 ], 
		i32 223, 
		i32 77, 
		i32 0, 
		i32 12, 
		i32 0, 
		i32 0
	},
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0x5c, i8 u0x80, i8 u0x6f, i8 u0x15, i8 u0xae, i8 u0x80, i8 u0x40, i8 u0x4d, i8 u0x99, i8 u0xb8, i8 u0xc1, i8 u0x83, i8 u0xb0, i8 u0xc2, i8 u0x1c, i8 u0x96 ], 
		i32 17, 
		i32 0, 
		i32 13, 
		i32 4, 
		i32 223, 
		i32 4294967295
	},
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0xc1, i8 u0x45, i8 u0x82, i8 u0x86, i8 u0x48, i8 u0xea, i8 u0x42, i8 u0x45, i8 u0x90, i8 u0x25, i8 u0x3c, i8 u0xb3, i8 u0xfc, i8 u0x6c, i8 u0x7e, i8 u0x00 ], 
		i32 14, 
		i32 2, 
		i32 18, 
		i32 12, 
		i32 240, 
		i32 77
	}
], align 4

@java_to_managed_hashes = dso_local local_unnamed_addr constant [252 x i32] [
	i32 u0x00842ef6,
	i32 u0x05d9344a,
	i32 u0x07a4cf45,
	i32 u0x0870c629,
	i32 u0x0a8b9fa2,
	i32 u0x0cefc51d,
	i32 u0x0d593592,
	i32 u0x0e0bd5fe,
	i32 u0x0ef9da7e,
	i32 u0x0f990044,
	i32 u0x1098bf1f,
	i32 u0x11075162,
	i32 u0x11e70a80,
	i32 u0x1379cf46,
	i32 u0x17966f54,
	i32 u0x18cc260c,
	i32 u0x1b07bc2a,
	i32 u0x1c4f2136,
	i32 u0x1c78a676,
	i32 u0x1d53391a,
	i32 u0x1db7910d,
	i32 u0x1e1c4c5b,
	i32 u0x1f7b8980,
	i32 u0x20e3cb88,
	i32 u0x210ffdd5,
	i32 u0x2196504d,
	i32 u0x21eb4e1a,
	i32 u0x225875e5,
	i32 u0x23c55b80,
	i32 u0x244acfb7,
	i32 u0x2610b9a6,
	i32 u0x26377c1b,
	i32 u0x2951a14f,
	i32 u0x29abefa7,
	i32 u0x2a30e3c1,
	i32 u0x2ab99c6e,
	i32 u0x2c880029,
	i32 u0x2e207964,
	i32 u0x31f4d35e,
	i32 u0x3261aa40,
	i32 u0x3458f402,
	i32 u0x34cb1075,
	i32 u0x34d8b738,
	i32 u0x351b11ea,
	i32 u0x37986ac9,
	i32 u0x39af8509,
	i32 u0x3ad2a434,
	i32 u0x3b6c522d,
	i32 u0x3d1ef4cf,
	i32 u0x3e2cfcbb,
	i32 u0x404de8e5,
	i32 u0x42226f3d,
	i32 u0x4267a12c,
	i32 u0x42806e97,
	i32 u0x428e37c5,
	i32 u0x42cae181,
	i32 u0x44928ac8,
	i32 u0x452d91ee,
	i32 u0x45c3b637,
	i32 u0x45c5f0b6,
	i32 u0x466387c7,
	i32 u0x46f0a5ce,
	i32 u0x47aefbcb,
	i32 u0x48536afc,
	i32 u0x48cf7201,
	i32 u0x4909eb21,
	i32 u0x4971bd48,
	i32 u0x4a0da35b,
	i32 u0x4aa09a38,
	i32 u0x4e8da86c,
	i32 u0x4f321eae,
	i32 u0x5324e2b1,
	i32 u0x53a10722,
	i32 u0x54d3ee40,
	i32 u0x54e07cc2,
	i32 u0x556c73e0,
	i32 u0x55855de4,
	i32 u0x598393d2,
	i32 u0x59ebe6b7,
	i32 u0x5a8b4a33,
	i32 u0x5b789b20,
	i32 u0x5b99f603,
	i32 u0x5c46cf0f,
	i32 u0x5c9a0f47,
	i32 u0x5ce3f665,
	i32 u0x5d3ebec4,
	i32 u0x5e98db97,
	i32 u0x5eb0453f,
	i32 u0x623db504,
	i32 u0x62a74ece,
	i32 u0x63b0cfdc,
	i32 u0x645f18d1,
	i32 u0x673e4a2f,
	i32 u0x674425c0,
	i32 u0x6772cde7,
	i32 u0x680d5870,
	i32 u0x68538a60,
	i32 u0x685e40dc,
	i32 u0x68d012ac,
	i32 u0x692713e9,
	i32 u0x6c78119e,
	i32 u0x6cbd2df6,
	i32 u0x6d7701d7,
	i32 u0x6fcd8797,
	i32 u0x710be132,
	i32 u0x7198b33f,
	i32 u0x736e6141,
	i32 u0x73c423e9,
	i32 u0x73e6a4f4,
	i32 u0x788f1d7c,
	i32 u0x78e14755,
	i32 u0x78e40c60,
	i32 u0x7910ab78,
	i32 u0x798be583,
	i32 u0x7afe67cd,
	i32 u0x7b24506e,
	i32 u0x7b65541c,
	i32 u0x7be53c8a,
	i32 u0x7cb3837d,
	i32 u0x7cd4e04c,
	i32 u0x7f9398f4,
	i32 u0x8044b6dc,
	i32 u0x809f0251,
	i32 u0x811ce4d6,
	i32 u0x837a4a19,
	i32 u0x84359543,
	i32 u0x8476db7f,
	i32 u0x872972c5,
	i32 u0x882f0430,
	i32 u0x892fb58d,
	i32 u0x896ed0df,
	i32 u0x8a2c2128,
	i32 u0x8b05f4a5,
	i32 u0x8be6082f,
	i32 u0x8dec1971,
	i32 u0x8e9f3eee,
	i32 u0x8f069249,
	i32 u0x8fd5a958,
	i32 u0x8fe5418e,
	i32 u0x919cf022,
	i32 u0x92d363af,
	i32 u0x930e47b4,
	i32 u0x93282e8a,
	i32 u0x93af5016,
	i32 u0x941a054d,
	i32 u0x944f4e2e,
	i32 u0x95cdfbbe,
	i32 u0x96210615,
	i32 u0x96cf7b15,
	i32 u0x97404b2a,
	i32 u0x983e5a6b,
	i32 u0x9a0c6a88,
	i32 u0x9a2c87bb,
	i32 u0x9a3488bc,
	i32 u0x9aa1992c,
	i32 u0x9c57601c,
	i32 u0x9dcdff84,
	i32 u0x9f14e862,
	i32 u0x9fd92494,
	i32 u0x9fe9bace,
	i32 u0xa0e4b076,
	i32 u0xa116e148,
	i32 u0xa36d157f,
	i32 u0xa3b2e2b4,
	i32 u0xa417775f,
	i32 u0xa4550a26,
	i32 u0xa47dcbfc,
	i32 u0xa517666a,
	i32 u0xa5cd93c5,
	i32 u0xa71905af,
	i32 u0xa7b1f929,
	i32 u0xa8eba636,
	i32 u0xa9fdd61b,
	i32 u0xaac24ab0,
	i32 u0xade8bd07,
	i32 u0xae1c3dfa,
	i32 u0xaeeaa2ba,
	i32 u0xb177265c,
	i32 u0xb2c0b546,
	i32 u0xb37f9d6a,
	i32 u0xb6a2eec6,
	i32 u0xb7da8da0,
	i32 u0xbad5f99a,
	i32 u0xbb416ba1,
	i32 u0xbb8a677d,
	i32 u0xbd11d918,
	i32 u0xbd88c8b1,
	i32 u0xbe62cc39,
	i32 u0xbf105747,
	i32 u0xc10f80fd,
	i32 u0xc20acd27,
	i32 u0xc260d6c3,
	i32 u0xc6836be7,
	i32 u0xc6ad4cd4,
	i32 u0xc8f9f1ee,
	i32 u0xc9018e26,
	i32 u0xcd48558b,
	i32 u0xce154ce3,
	i32 u0xce9b9500,
	i32 u0xcfea767e,
	i32 u0xd0335bb3,
	i32 u0xd162b31e,
	i32 u0xd3617f4b,
	i32 u0xd3efad7f,
	i32 u0xd41d01f8,
	i32 u0xd49b9edc,
	i32 u0xd5172b76,
	i32 u0xd8fb6eb6,
	i32 u0xd91057d7,
	i32 u0xd9f3f0ed,
	i32 u0xda0f898e,
	i32 u0xda328ce7,
	i32 u0xda591c48,
	i32 u0xdb6088fa,
	i32 u0xddd316f1,
	i32 u0xde37835b,
	i32 u0xdf02126a,
	i32 u0xe2576d5f,
	i32 u0xe284f7a4,
	i32 u0xe4ea2777,
	i32 u0xe53e6412,
	i32 u0xe63502a5,
	i32 u0xe65561f5,
	i32 u0xe96e8f1a,
	i32 u0xea53acd7,
	i32 u0xea7fa2e5,
	i32 u0xeab7e66d,
	i32 u0xead9e033,
	i32 u0xeadbd171,
	i32 u0xeaf4962e,
	i32 u0xed853ad5,
	i32 u0xee283088,
	i32 u0xee846bb9,
	i32 u0xef7b2b41,
	i32 u0xefcdc057,
	i32 u0xf13cc660,
	i32 u0xf48fde0d,
	i32 u0xf4c4f654,
	i32 u0xf6383c1e,
	i32 u0xf743864a,
	i32 u0xf7ef9414,
	i32 u0xf8c5cf12,
	i32 u0xfb5b0986,
	i32 u0xfbaabea6,
	i32 u0xfc95feec,
	i32 u0xfcf1080f,
	i32 u0xfd61fd80,
	i32 u0xfdbfa0a2,
	i32 u0xfded7823,
	i32 u0xfe135861,
	i32 u0xfe5a18b1,
	i32 u0xff848ff0
], align 4

@modules_map_data = dso_local local_unnamed_addr constant [254 x %struct.TypeMapModuleEntry] [
			%struct.TypeMapModuleEntry {
		i32 u0x006d5449, 
		i32 4366, 
		i32 32, 
		i32 199
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0090c23b, 
		i32 388, 
		i32 47, 
		i32 251
	},
	%struct.TypeMapModuleEntry {
		i32 u0x032a6cff, 
		i32 1717, 
		i32 54, 
		i32 197
	},
	%struct.TypeMapModuleEntry {
		i32 u0x03e3db67, 
		i32 5040, 
		i32 40, 
		i32 102
	},
	%struct.TypeMapModuleEntry {
		i32 u0x05b39e22, 
		i32 1228, 
		i32 21, 
		i32 119
	},
	%struct.TypeMapModuleEntry {
		i32 u0x06f3fbc1, 
		i32 860, 
		i32 25, 
		i32 180
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0a3c7345, 
		i32 1392, 
		i32 16, 
		i32 240
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0ad80ecb, 
		i32 1534, 
		i32 45, 
		i32 249
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0bb7709a, 
		i32 1905, 
		i32 42, 
		i32 57
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0c95d443, 
		i32 3441, 
		i32 30, 
		i32 89
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0e94b9ba, 
		i32 3878, 
		i32 26, 
		i32 71
	},
	%struct.TypeMapModuleEntry {
		i32 u0x122ba793, 
		i32 1515, 
		i32 18, 
		i32 138
	},
	%struct.TypeMapModuleEntry {
		i32 u0x12312abc, 
		i32 6038, 
		i32 14, 
		i32 136
	},
	%struct.TypeMapModuleEntry {
		i32 u0x16327e29, 
		i32 5183, 
		i32 32, 
		i32 46
	},
	%struct.TypeMapModuleEntry {
		i32 u0x172c2d9e, 
		i32 4945, 
		i32 30, 
		i32 84
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1750ae1d, 
		i32 3472, 
		i32 49, 
		i32 86
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1787d288, 
		i32 6268, 
		i32 26, 
		i32 157
	},
	%struct.TypeMapModuleEntry {
		i32 u0x17bf9ea8, 
		i32 3623, 
		i32 47, 
		i32 96
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1833c2ab, 
		i32 4238, 
		i32 23, 
		i32 151
	},
	%struct.TypeMapModuleEntry {
		i32 u0x185e43d7, 
		i32 2319, 
		i32 34, 
		i32 228
	},
	%struct.TypeMapModuleEntry {
		i32 u0x210f333d, 
		i32 0, 
		i32 39, 
		i32 87
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2146e763, 
		i32 5315, 
		i32 34, 
		i32 123
	},
	%struct.TypeMapModuleEntry {
		i32 u0x23271c3f, 
		i32 2899, 
		i32 53, 
		i32 76
	},
	%struct.TypeMapModuleEntry {
		i32 u0x23335535, 
		i32 4474, 
		i32 27, 
		i32 20
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2401ee15, 
		i32 6249, 
		i32 18, 
		i32 201
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2534f358, 
		i32 145, 
		i32 55, 
		i32 238
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2583e456, 
		i32 909, 
		i32 47, 
		i32 217
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2af7058b, 
		i32 6020, 
		i32 17, 
		i32 6
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2c8f8179, 
		i32 4444, 
		i32 29, 
		i32 169
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2ca97ddf, 
		i32 4590, 
		i32 25, 
		i32 67
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2d201929, 
		i32 4557, 
		i32 32, 
		i32 48
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2d4ea97a, 
		i32 4032, 
		i32 19, 
		i32 212
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2edec60d, 
		i32 3581, 
		i32 41, 
		i32 187
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2f009280, 
		i32 1798, 
		i32 47, 
		i32 203
	},
	%struct.TypeMapModuleEntry {
		i32 u0x30ed9f1e, 
		i32 5818, 
		i32 12, 
		i32 11
	},
	%struct.TypeMapModuleEntry {
		i32 u0x30f61ba2, 
		i32 6514, 
		i32 21, 
		i32 83
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3154426a, 
		i32 5455, 
		i32 31, 
		i32 31
	},
	%struct.TypeMapModuleEntry {
		i32 u0x32e8e473, 
		i32 6461, 
		i32 21, 
		i32 175
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3313e4b9, 
		i32 5081, 
		i32 66, 
		i32 2
	},
	%struct.TypeMapModuleEntry {
		i32 u0x358ffe39, 
		i32 6498, 
		i32 15, 
		i32 241
	},
	%struct.TypeMapModuleEntry {
		i32 u0x36edca22, 
		i32 6402, 
		i32 29, 
		i32 215
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3a1e2841, 
		i32 3406, 
		i32 34, 
		i32 140
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3ba058d1, 
		i32 100, 
		i32 44, 
		i32 104
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3cb8c935, 
		i32 3791, 
		i32 30, 
		i32 61
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3d69258c, 
		i32 957, 
		i32 58, 
		i32 196
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3f721fca, 
		i32 4702, 
		i32 43, 
		i32 22
	},
	%struct.TypeMapModuleEntry {
		i32 u0x400c89c4, 
		i32 1107, 
		i32 22, 
		i32 225
	},
	%struct.TypeMapModuleEntry {
		i32 u0x40103ac2, 
		i32 1299, 
		i32 33, 
		i32 108
	},
	%struct.TypeMapModuleEntry {
		i32 u0x40118985, 
		i32 2773, 
		i32 35, 
		i32 36
	},
	%struct.TypeMapModuleEntry {
		i32 u0x412c01e7, 
		i32 1452, 
		i32 29, 
		i32 211
	},
	%struct.TypeMapModuleEntry {
		i32 u0x43cbbf2c, 
		i32 6642, 
		i32 35, 
		i32 204
	},
	%struct.TypeMapModuleEntry {
		i32 u0x457a5432, 
		i32 1374, 
		i32 17, 
		i32 78
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4727345b, 
		i32 621, 
		i32 26, 
		i32 209
	},
	%struct.TypeMapModuleEntry {
		i32 u0x481b3a2b, 
		i32 2354, 
		i32 43, 
		i32 234
	},
	%struct.TypeMapModuleEntry {
		i32 u0x494fd763, 
		i32 6328, 
		i32 16, 
		i32 220
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4a09af62, 
		i32 5350, 
		i32 34, 
		i32 224
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4a4f5a6a, 
		i32 201, 
		i32 26, 
		i32 205
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4bc3efc0, 
		i32 73, 
		i32 26, 
		i32 206
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4c39b64a, 
		i32 4311, 
		i32 22, 
		i32 116
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4c835260, 
		i32 1071, 
		i32 35, 
		i32 171
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4d44182e, 
		i32 4746, 
		i32 55, 
		i32 173
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4f139185, 
		i32 5918, 
		i32 20, 
		i32 90
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4f45321f, 
		i32 6821, 
		i32 38, 
		i32 200
	},
	%struct.TypeMapModuleEntry {
		i32 u0x511c1318, 
		i32 4616, 
		i32 35, 
		i32 55
	},
	%struct.TypeMapModuleEntry {
		i32 u0x53a3ac2b, 
		i32 1602, 
		i32 17, 
		i32 70
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5453a486, 
		i32 3710, 
		i32 45, 
		i32 85
	},
	%struct.TypeMapModuleEntry {
		i32 u0x57cc8b83, 
		i32 1130, 
		i32 22, 
		i32 247
	},
	%struct.TypeMapModuleEntry {
		i32 u0x57cf6c2c, 
		i32 2519, 
		i32 26, 
		i32 59
	},
	%struct.TypeMapModuleEntry {
		i32 u0x58798862, 
		i32 833, 
		i32 26, 
		i32 193
	},
	%struct.TypeMapModuleEntry {
		i32 u0x59fe8a86, 
		i32 1409, 
		i32 24, 
		i32 242
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5becbcbf, 
		i32 6382, 
		i32 19, 
		i32 221
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5c4ff70f, 
		i32 4915, 
		i32 29, 
		i32 149
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5d73c9a5, 
		i32 688, 
		i32 23, 
		i32 181
	},
	%struct.TypeMapModuleEntry {
		i32 u0x643f186f, 
		i32 2439, 
		i32 35, 
		i32 80
	},
	%struct.TypeMapModuleEntry {
		i32 u0x645065c2, 
		i32 712, 
		i32 27, 
		i32 16
	},
	%struct.TypeMapModuleEntry {
		i32 u0x64c9854a, 
		i32 3853, 
		i32 24, 
		i32 170
	},
	%struct.TypeMapModuleEntry {
		i32 u0x65374da9, 
		i32 5527, 
		i32 32, 
		i32 51
	},
	%struct.TypeMapModuleEntry {
		i32 u0x67bcbbbd, 
		i32 6773, 
		i32 30, 
		i32 69
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6988dad3, 
		i32 1250, 
		i32 25, 
		i32 233
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6d425aa8, 
		i32 2856, 
		i32 42, 
		i32 112
	},
	%struct.TypeMapModuleEntry {
		i32 u0x70d6a19e, 
		i32 3155, 
		i32 37, 
		i32 213
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71654ef4, 
		i32 6678, 
		i32 19, 
		i32 50
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71bfaf88, 
		i32 4209, 
		i32 28, 
		i32 77
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71e6fd1b, 
		i32 5285, 
		i32 29, 
		i32 222
	},
	%struct.TypeMapModuleEntry {
		i32 u0x721724ad, 
		i32 6910, 
		i32 39, 
		i32 174
	},
	%struct.TypeMapModuleEntry {
		i32 u0x72879948, 
		i32 6571, 
		i32 31, 
		i32 124
	},
	%struct.TypeMapModuleEntry {
		i32 u0x737a40c7, 
		i32 6432, 
		i32 28, 
		i32 12
	},
	%struct.TypeMapModuleEntry {
		i32 u0x74c3dc6d, 
		i32 6089, 
		i32 32, 
		i32 97
	},
	%struct.TypeMapModuleEntry {
		i32 u0x75204ff4, 
		i32 6053, 
		i32 19, 
		i32 194
	},
	%struct.TypeMapModuleEntry {
		i32 u0x76c7d716, 
		i32 2634, 
		i32 35, 
		i32 227
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7732d02a, 
		i32 5596, 
		i32 30, 
		i32 163
	},
	%struct.TypeMapModuleEntry {
		i32 u0x785a8d50, 
		i32 2976, 
		i32 20, 
		i32 216
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7ae0f373, 
		i32 5385, 
		i32 20, 
		i32 178
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7aeea472, 
		i32 2578, 
		i32 55, 
		i32 168
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c54d6ad, 
		i32 567, 
		i32 29, 
		i32 143
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c7d5c4f, 
		i32 3292, 
		i32 36, 
		i32 114
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c8db39c, 
		i32 2670, 
		i32 35, 
		i32 177
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7e8df79b, 
		i32 2135, 
		i32 37, 
		i32 3
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7e962720, 
		i32 2725, 
		i32 47, 
		i32 128
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7f19e6f4, 
		i32 5878, 
		i32 19, 
		i32 1
	},
	%struct.TypeMapModuleEntry {
		i32 u0x80bd3b3f, 
		i32 4286, 
		i32 24, 
		i32 27
	},
	%struct.TypeMapModuleEntry {
		i32 u0x814f1e83, 
		i32 6483, 
		i32 14, 
		i32 18
	},
	%struct.TypeMapModuleEntry {
		i32 u0x81acec89, 
		i32 2475, 
		i32 43, 
		i32 23
	},
	%struct.TypeMapModuleEntry {
		i32 u0x81f97ddf, 
		i32 3268, 
		i32 23, 
		i32 47
	},
	%struct.TypeMapModuleEntry {
		i32 u0x84b71b69, 
		i32 2210, 
		i32 44, 
		i32 88
	},
	%struct.TypeMapModuleEntry {
		i32 u0x85195bd7, 
		i32 6073, 
		i32 15, 
		i32 63
	},
	%struct.TypeMapModuleEntry {
		i32 u0x852d5f9b, 
		i32 3549, 
		i32 31, 
		i32 144
	},
	%struct.TypeMapModuleEntry {
		i32 u0x86f6c597, 
		i32 4334, 
		i32 31, 
		i32 183
	},
	%struct.TypeMapModuleEntry {
		i32 u0x876d6d4c, 
		i32 3671, 
		i32 38, 
		i32 161
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87a2c8e3, 
		i32 1638, 
		i32 28, 
		i32 248
	},
	%struct.TypeMapModuleEntry {
		i32 u0x88ecc4a9, 
		i32 3940, 
		i32 23, 
		i32 37
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8a7fc8f7, 
		i32 886, 
		i32 22, 
		i32 182
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8af6fe12, 
		i32 5406, 
		i32 23, 
		i32 43
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8c8b5e14, 
		i32 4976, 
		i32 28, 
		i32 218
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8e0424ea, 
		i32 5898, 
		i32 19, 
		i32 237
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8ea3b5b6, 
		i32 1204, 
		i32 23, 
		i32 191
	},
	%struct.TypeMapModuleEntry {
		i32 u0x902d4477, 
		i32 2546, 
		i32 31, 
		i32 130
	},
	%struct.TypeMapModuleEntry {
		i32 u0x929e8ac8, 
		i32 1772, 
		i32 25, 
		i32 111
	},
	%struct.TypeMapModuleEntry {
		i32 u0x93537357, 
		i32 3905, 
		i32 34, 
		i32 232
	},
	%struct.TypeMapModuleEntry {
		i32 u0x936dd9cd, 
		i32 6888, 
		i32 21, 
		i32 9
	},
	%struct.TypeMapModuleEntry {
		i32 u0x942f4831, 
		i32 2283, 
		i32 35, 
		i32 109
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94b84716, 
		i32 2997, 
		i32 33, 
		i32 49
	},
	%struct.TypeMapModuleEntry {
		i32 u0x96fca08a, 
		i32 2706, 
		i32 18, 
		i32 154
	},
	%struct.TypeMapModuleEntry {
		i32 u0x982452e2, 
		i32 1276, 
		i32 22, 
		i32 133
	},
	%struct.TypeMapModuleEntry {
		i32 u0x999371ad, 
		i32 6139, 
		i32 19, 
		i32 29
	},
	%struct.TypeMapModuleEntry {
		i32 u0x99ec23f4, 
		i32 648, 
		i32 39, 
		i32 131
	},
	%struct.TypeMapModuleEntry {
		i32 u0x99f7bf7a, 
		i32 4124, 
		i32 30, 
		i32 0
	},
	%struct.TypeMapModuleEntry {
		i32 u0x99fafaa0, 
		i32 495, 
		i32 25, 
		i32 33
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ace61cf, 
		i32 543, 
		i32 23, 
		i32 172
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ae32795, 
		i32 3964, 
		i32 35, 
		i32 122
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa0a05887, 
		i32 5430, 
		i32 24, 
		i32 13
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa1f71cdd, 
		i32 6159, 
		i32 15, 
		i32 101
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa288690f, 
		i32 6122, 
		i32 16, 
		i32 8
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa3c45b72, 
		i32 5717, 
		i32 19, 
		i32 73
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa41f59b0, 
		i32 5691, 
		i32 25, 
		i32 64
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa42d22f6, 
		i32 4858, 
		i32 22, 
		i32 250
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa4e7d0ad, 
		i32 3329, 
		i32 42, 
		i32 210
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa4fabded, 
		i32 4652, 
		i32 49, 
		i32 62
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa52fc5d6, 
		i32 228, 
		i32 47, 
		i32 179
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa5a11bec, 
		i32 4084, 
		i32 15, 
		i32 148
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa5b9c450, 
		i32 5627, 
		i32 31, 
		i32 56
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa7541f99, 
		i32 4802, 
		i32 31, 
		i32 75
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa77cf9fa, 
		i32 597, 
		i32 23, 
		i32 145
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa8fa6cea, 
		i32 3756, 
		i32 34, 
		i32 7
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa90dba0c, 
		i32 4881, 
		i32 33, 
		i32 113
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa9520bd4, 
		i32 6950, 
		i32 40, 
		i32 110
	},
	%struct.TypeMapModuleEntry {
		i32 u0xadf2a923, 
		i32 2398, 
		i32 40, 
		i32 74
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaf3e0ae3, 
		i32 1667, 
		i32 22, 
		i32 117
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb05e0263, 
		i32 4155, 
		i32 23, 
		i32 39
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb1a151d2, 
		i32 5767, 
		i32 50, 
		i32 153
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb1f4031c, 
		i32 3522, 
		i32 26, 
		i32 146
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb27b103f, 
		i32 1434, 
		i32 17, 
		i32 176
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb28a49ba, 
		i32 4052, 
		i32 31, 
		i32 72
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb2ab0590, 
		i32 1153, 
		i32 25, 
		i32 40
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb40369bf, 
		i32 5560, 
		i32 35, 
		i32 126
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb46619ba, 
		i32 6217, 
		i32 14, 
		i32 32
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb56e9f10, 
		i32 6719, 
		i32 22, 
		i32 25
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb60240c5, 
		i32 1179, 
		i32 24, 
		i32 147
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb7beaa8d, 
		i32 2048, 
		i32 56, 
		i32 106
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbbbc8cdf, 
		i32 276, 
		i32 58, 
		i32 202
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbbd1e2b5, 
		i32 5251, 
		i32 33, 
		i32 207
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbca69053, 
		i32 6860, 
		i32 27, 
		i32 245
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbce61e8c, 
		i32 364, 
		i32 23, 
		i32 137
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbecba261, 
		i32 740, 
		i32 27, 
		i32 155
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbedfaea5, 
		i32 809, 
		i32 23, 
		i32 134
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbf345395, 
		i32 5939, 
		i32 19, 
		i32 198
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc024b34d, 
		i32 4000, 
		i32 31, 
		i32 24
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc05f9ccb, 
		i32 6742, 
		i32 30, 
		i32 223
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc0b19fa2, 
		i32 436, 
		i32 58, 
		i32 65
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc14cdca5, 
		i32 1482, 
		i32 32, 
		i32 107
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc18b19bd, 
		i32 5854, 
		i32 23, 
		i32 195
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc1bb5212, 
		i32 1948, 
		i32 53, 
		i32 45
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc2565031, 
		i32 335, 
		i32 28, 
		i32 226
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc4b24238, 
		i32 6175, 
		i32 23, 
		i32 246
	},
	%struct.TypeMapModuleEntry {
		i32 u0xccf65cf0, 
		i32 4421, 
		i32 22, 
		i32 243
	},
	%struct.TypeMapModuleEntry {
		i32 u0xcd089b3f, 
		i32 6698, 
		i32 20, 
		i32 19
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd02bb622, 
		i32 4502, 
		i32 30, 
		i32 188
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd032dc84, 
		i32 5831, 
		i32 22, 
		i32 44
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd0c2300c, 
		i32 6232, 
		i32 16, 
		i32 118
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1937f7f, 
		i32 6345, 
		i32 36, 
		i32 82
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1be8352, 
		i32 5737, 
		i32 29, 
		i32 53
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd5ee5cbf, 
		i32 5959, 
		i32 29, 
		i32 141
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdab5df9b, 
		i32 6603, 
		i32 38, 
		i32 58
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdb01576b, 
		i32 1044, 
		i32 26, 
		i32 21
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdc29b37c, 
		i32 4834, 
		i32 23, 
		i32 41
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdc29eb36, 
		i32 5487, 
		i32 39, 
		i32 189
	},
	%struct.TypeMapModuleEntry {
		i32 u0xde787564, 
		i32 2105, 
		i32 29, 
		i32 30
	},
	%struct.TypeMapModuleEntry {
		i32 u0xde9b7fa2, 
		i32 1620, 
		i32 17, 
		i32 190
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdf554921, 
		i32 3822, 
		i32 30, 
		i32 81
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe28c0bec, 
		i32 1016, 
		i32 27, 
		i32 166
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe63ce13c, 
		i32 3056, 
		i32 46, 
		i32 38
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe65e1932, 
		i32 768, 
		i32 40, 
		i32 15
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe6d12949, 
		i32 6311, 
		i32 16, 
		i32 68
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe6eab673, 
		i32 1333, 
		i32 18, 
		i32 115
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe77ad2ea, 
		i32 6295, 
		i32 15, 
		i32 34
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe7e37d0a, 
		i32 5148, 
		i32 34, 
		i32 26
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe8f31a81, 
		i32 3372, 
		i32 33, 
		i32 52
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe9000e2b, 
		i32 2255, 
		i32 27, 
		i32 132
	},
	%struct.TypeMapModuleEntry {
		i32 u0xea32f053, 
		i32 4533, 
		i32 23, 
		i32 95
	},
	%struct.TypeMapModuleEntry {
		i32 u0xea4f6c83, 
		i32 6536, 
		i32 34, 
		i32 231
	},
	%struct.TypeMapModuleEntry {
		i32 u0xec3fe664, 
		i32 1690, 
		i32 26, 
		i32 42
	},
	%struct.TypeMapModuleEntry {
		i32 u0xec4279b7, 
		i32 40, 
		i32 32, 
		i32 28
	},
	%struct.TypeMapModuleEntry {
		i32 u0xecb1af7e, 
		i32 5005, 
		i32 34, 
		i32 35
	},
	%struct.TypeMapModuleEntry {
		i32 u0xece44931, 
		i32 4179, 
		i32 29, 
		i32 94
	},
	%struct.TypeMapModuleEntry {
		i32 u0xedf22fb4, 
		i32 4262, 
		i32 23, 
		i32 103
	},
	%struct.TypeMapModuleEntry {
		i32 u0xeeff84b4, 
		i32 6804, 
		i32 16, 
		i32 54
	},
	%struct.TypeMapModuleEntry {
		i32 u0xefccd2e9, 
		i32 1846, 
		i32 58, 
		i32 125
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf0c8a638, 
		i32 2002, 
		i32 45, 
		i32 236
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf19a7b41, 
		i32 1352, 
		i32 21, 
		i32 139
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf24bbe3a, 
		i32 521, 
		i32 21, 
		i32 230
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf3a5e091, 
		i32 2809, 
		i32 46, 
		i32 160
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf3b2daee, 
		i32 2173, 
		i32 36, 
		i32 192
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf54115d4, 
		i32 4399, 
		i32 21, 
		i32 105
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf61e6075, 
		i32 3031, 
		i32 24, 
		i32 167
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf8082eec, 
		i32 2953, 
		i32 22, 
		i32 185
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf88d3f38, 
		i32 3103, 
		i32 51, 
		i32 10
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfa2a0cd8, 
		i32 1580, 
		i32 21, 
		i32 152
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfa7d26e8, 
		i32 6199, 
		i32 17, 
		i32 214
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfbfb7fd1, 
		i32 3193, 
		i32 74, 
		i32 165
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfd3563e7, 
		i32 5216, 
		i32 34, 
		i32 91
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfd646fae, 
		i32 5659, 
		i32 31, 
		i32 17
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfdac30d7, 
		i32 4100, 
		i32 23, 
		i32 120
	},
	%struct.TypeMapModuleEntry {
		i32 u0xffa166c9, 
		i32 5989, 
		i32 30, 
		i32 98
	},

			%struct.TypeMapModuleEntry {
		i32 u0x0caf6561, 
		i32 7544, 
		i32 38, 
		i32 158
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0e0f77b0, 
		i32 7009, 
		i32 42, 
		i32 150
	},
	%struct.TypeMapModuleEntry {
		i32 u0x16fa231e, 
		i32 7296, 
		i32 40, 
		i32 129
	},
	%struct.TypeMapModuleEntry {
		i32 u0x293f2064, 
		i32 7423, 
		i32 35, 
		i32 235
	},
	%struct.TypeMapModuleEntry {
		i32 u0x33125d5b, 
		i32 7337, 
		i32 41, 
		i32 79
	},
	%struct.TypeMapModuleEntry {
		i32 u0x49b32831, 
		i32 7379, 
		i32 43, 
		i32 93
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5a76ea15, 
		i32 7052, 
		i32 28, 
		i32 186
	},
	%struct.TypeMapModuleEntry {
		i32 u0x641287fc, 
		i32 7249, 
		i32 46, 
		i32 60
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8e981131, 
		i32 7209, 
		i32 39, 
		i32 219
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94a6c202, 
		i32 7146, 
		i32 34, 
		i32 92
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbae93565, 
		i32 7081, 
		i32 34, 
		i32 66
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbd24884d, 
		i32 7116, 
		i32 29, 
		i32 100
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc4340ff0, 
		i32 7583, 
		i32 37, 
		i32 184
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc749ff96, 
		i32 7496, 
		i32 47, 
		i32 208
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdbc25c8a, 
		i32 7181, 
		i32 27, 
		i32 156
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe7e6fb39, 
		i32 6991, 
		i32 17, 
		i32 4
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfb203913, 
		i32 7459, 
		i32 36, 
		i32 244
	},

			%struct.TypeMapModuleEntry {
		i32 u0x02e312e8, 
		i32 7902, 
		i32 31, 
		i32 164
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1c60d65b, 
		i32 7873, 
		i32 28, 
		i32 159
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2c1ea514, 
		i32 7621, 
		i32 24, 
		i32 5
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3ddfe9d6, 
		i32 7815, 
		i32 28, 
		i32 127
	},
	%struct.TypeMapModuleEntry {
		i32 u0x70a34fe7, 
		i32 7787, 
		i32 27, 
		i32 135
	},
	%struct.TypeMapModuleEntry {
		i32 u0x802a2de6, 
		i32 7934, 
		i32 24, 
		i32 162
	},
	%struct.TypeMapModuleEntry {
		i32 u0x95908164, 
		i32 7704, 
		i32 26, 
		i32 239
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa774c0fd, 
		i32 11039, 
		i32 26, 
		i32 221
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaae8e051, 
		i32 11066, 
		i32 23, 
		i32 118
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaba985a2, 
		i32 7676, 
		i32 27, 
		i32 121
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1799a11, 
		i32 7844, 
		i32 28, 
		i32 99
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe1c9dfd3, 
		i32 7646, 
		i32 29, 
		i32 142
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf4c2835d, 
		i32 7759, 
		i32 27, 
		i32 14
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf8ccd062, 
		i32 7731, 
		i32 27, 
		i32 229
	}
], align 4

@modules_duplicates_data = dso_local local_unnamed_addr constant [79 x %struct.TypeMapModuleEntry] [
			%struct.TypeMapModuleEntry {
		i32 u0x049194c8, 
		i32 8928, 
		i32 28, 
		i32 152
	},
	%struct.TypeMapModuleEntry {
		i32 u0x06396723, 
		i32 8467, 
		i32 34, 
		i32 16
	},
	%struct.TypeMapModuleEntry {
		i32 u0x07afb5b4, 
		i32 10928, 
		i32 28, 
		i32 83
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1336b9dd, 
		i32 10159, 
		i32 22, 
		i32 148
	},
	%struct.TypeMapModuleEntry {
		i32 u0x19a65b16, 
		i32 9819, 
		i32 40, 
		i32 52
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1d96bb5f, 
		i32 10560, 
		i32 37, 
		i32 163
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1fed1401, 
		i32 8902, 
		i32 25, 
		i32 138
	},
	%struct.TypeMapModuleEntry {
		i32 u0x240a140d, 
		i32 11015, 
		i32 23, 
		i32 54
	},
	%struct.TypeMapModuleEntry {
		i32 u0x250c970c, 
		i32 8304, 
		i32 33, 
		i32 205
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2db42622, 
		i32 8436, 
		i32 30, 
		i32 181
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3573fd78, 
		i32 10040, 
		i32 32, 
		i32 61
	},
	%struct.TypeMapModuleEntry {
		i32 u0x39f4e2d2, 
		i32 8849, 
		i32 52, 
		i32 249
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3dd710ae, 
		i32 10282, 
		i32 40, 
		i32 113
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3e63fe42, 
		i32 8621, 
		i32 29, 
		i32 247
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3f10c419, 
		i32 8132, 
		i32 54, 
		i32 179
	},
	%struct.TypeMapModuleEntry {
		i32 u0x407aa31c, 
		i32 8098, 
		i32 33, 
		i32 206
	},
	%struct.TypeMapModuleEntry {
		i32 u0x43ac48b9, 
		i32 9516, 
		i32 31, 
		i32 167
	},
	%struct.TypeMapModuleEntry {
		i32 u0x50ba1123, 
		i32 8365, 
		i32 33, 
		i32 226
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5425d28a, 
		i32 8502, 
		i32 54, 
		i32 217
	},
	%struct.TypeMapModuleEntry {
		i32 u0x585136ec, 
		i32 7959, 
		i32 46, 
		i32 87
	},
	%struct.TypeMapModuleEntry {
		i32 u0x599b5dab, 
		i32 9945, 
		i32 48, 
		i32 187
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5a712091, 
		i32 8684, 
		i32 31, 
		i32 147
	},
	%struct.TypeMapModuleEntry {
		i32 u0x615608ea, 
		i32 8187, 
		i32 28, 
		i32 205
	},
	%struct.TypeMapModuleEntry {
		i32 u0x61f67d7d, 
		i32 10747, 
		i32 27, 
		i32 90
	},
	%struct.TypeMapModuleEntry {
		i32 u0x67e3bdbc, 
		i32 8776, 
		i32 32, 
		i32 233
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6cc60f9e, 
		i32 10354, 
		i32 41, 
		i32 35
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6f6c1b5a, 
		i32 10073, 
		i32 32, 
		i32 81
	},
	%struct.TypeMapModuleEntry {
		i32 u0x73235636, 
		i32 9788, 
		i32 30, 
		i32 47
	},
	%struct.TypeMapModuleEntry {
		i32 u0x73836354, 
		i32 9860, 
		i32 56, 
		i32 86
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7433310d, 
		i32 10444, 
		i32 73, 
		i32 2
	},
	%struct.TypeMapModuleEntry {
		i32 u0x746322db, 
		i32 8338, 
		i32 26, 
		i32 226
	},
	%struct.TypeMapModuleEntry {
		i32 u0x758b960f, 
		i32 8957, 
		i32 61, 
		i32 197
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c2f0b9c, 
		i32 9177, 
		i32 50, 
		i32 234
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8064e9dc, 
		i32 9466, 
		i32 49, 
		i32 112
	},
	%struct.TypeMapModuleEntry {
		i32 u0x865c17ee, 
		i32 8651, 
		i32 32, 
		i32 40
	},
	%struct.TypeMapModuleEntry {
		i32 u0x86b155b5, 
		i32 10906, 
		i32 21, 
		i32 18
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87557b9b, 
		i32 10720, 
		i32 26, 
		i32 1
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87b4e344, 
		i32 8399, 
		i32 36, 
		i32 143
	},
	%struct.TypeMapModuleEntry {
		i32 u0x89e83db8, 
		i32 9743, 
		i32 44, 
		i32 213
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8e07682f, 
		i32 10239, 
		i32 42, 
		i32 55
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94a42e96, 
		i32 10625, 
		i32 36, 
		i32 53
	},
	%struct.TypeMapModuleEntry {
		i32 u0x950812b4, 
		i32 8216, 
		i32 54, 
		i32 251
	},
	%struct.TypeMapModuleEntry {
		i32 u0x96220587, 
		i32 8747, 
		i32 28, 
		i32 119
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9636f087, 
		i32 10133, 
		i32 25, 
		i32 37
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9781961f, 
		i32 9325, 
		i32 42, 
		i32 227
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ad28e10, 
		i32 10662, 
		i32 57, 
		i32 153
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9b06f7e1, 
		i32 10877, 
		i32 28, 
		i32 175
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9dbf5e3f, 
		i32 10839, 
		i32 37, 
		i32 98
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9e104827, 
		i32 10323, 
		i32 30, 
		i32 41
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9f82dd9e, 
		i32 10182, 
		i32 56, 
		i32 62
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa2ca1f27, 
		i32 10802, 
		i32 36, 
		i32 141
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaa48c441, 
		i32 8809, 
		i32 39, 
		i32 107
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaccb9495, 
		i32 9548, 
		i32 53, 
		i32 38
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaee792e5, 
		i32 10988, 
		i32 26, 
		i32 50
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaf38e600, 
		i32 9994, 
		i32 45, 
		i32 161
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaf8fbbbf, 
		i32 10775, 
		i32 26, 
		i32 198
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb137896d, 
		i32 9368, 
		i32 54, 
		i32 128
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb8367e70, 
		i32 9661, 
		i32 81, 
		i32 165
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb8bbd734, 
		i32 8271, 
		i32 32, 
		i32 33
	},
	%struct.TypeMapModuleEntry {
		i32 u0xba7604e5, 
		i32 8716, 
		i32 30, 
		i32 191
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbec55d28, 
		i32 10518, 
		i32 41, 
		i32 26
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc2fc5491, 
		i32 10396, 
		i32 47, 
		i32 102
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc3610c2f, 
		i32 9291, 
		i32 33, 
		i32 59
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc3e1ba80, 
		i32 10957, 
		i32 30, 
		i32 246
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc5d620e2, 
		i32 9423, 
		i32 42, 
		i32 36
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc80cf051, 
		i32 8046, 
		i32 51, 
		i32 104
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd406695f, 
		i32 9917, 
		i32 27, 
		i32 216
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd5af311e, 
		i32 9074, 
		i32 49, 
		i32 57
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd6dc9343, 
		i32 8591, 
		i32 29, 
		i32 225
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd7201931, 
		i32 10598, 
		i32 26, 
		i32 73
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd856d00f, 
		i32 9228, 
		i32 62, 
		i32 168
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdddaef8f, 
		i32 8557, 
		i32 33, 
		i32 21
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe2becd8b, 
		i32 10106, 
		i32 26, 
		i32 170
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe35e1fc9, 
		i32 9124, 
		i32 52, 
		i32 236
	},
	%struct.TypeMapModuleEntry {
		i32 u0xedd1ccd1, 
		i32 9602, 
		i32 58, 
		i32 10
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfe5258f4, 
		i32 9019, 
		i32 54, 
		i32 203
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfeb00079, 
		i32 8006, 
		i32 39, 
		i32 28
	},

			%struct.TypeMapModuleEntry {
		i32 u0x21239c95, 
		i32 11090, 
		i32 33, 
		i32 5
	},
	%struct.TypeMapModuleEntry {
		i32 u0xffe59a0c, 
		i32 11124, 
		i32 30, 
		i32 5
	}
], align 4

@java_to_managed_map = dso_local local_unnamed_addr constant [252 x %struct.TypeMapJava] [
	%struct.TypeMapJava {
		i32 0, 
		i32 4124, 
		i32 30, 
		i32 u0x0200019a, 
		i32 4072, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5878, 
		i32 19, 
		i32 u0x020001f4, 
		i32 5819, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5081, 
		i32 66, 
		i32 u0x020001c6, 
		i32 5023, 
		i32 66
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2135, 
		i32 37, 
		i32 u0x02000105, 
		i32 2147, 
		i32 37
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6991, 
		i32 17, 
		i32 u0x02000003, 
		i32 6908, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7621, 
		i32 24, 
		i32 u0x02000003, 
		i32 7636, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6020, 
		i32 17, 
		i32 u0x020001ff, 
		i32 5957, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3756, 
		i32 34, 
		i32 u0x0200016a, 
		i32 3723, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6122, 
		i32 16, 
		i32 u0x02000204, 
		i32 6059, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6888, 
		i32 21, 
		i32 u0x0200022c, 
		i32 6821, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3103, 
		i32 51, 
		i32 u0x02000138, 
		i32 3096, 
		i32 49
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5818, 
		i32 12, 
		i32 u0x020001f1, 
		i32 5759, 
		i32 12
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6432, 
		i32 28, 
		i32 u0x02000214, 
		i32 6371, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5430, 
		i32 24, 
		i32 u0x020001d8, 
		i32 5371, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7759, 
		i32 27, 
		i32 u0x0200003c, 
		i32 7668, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 768, 
		i32 40, 
		i32 u0x020000ac, 
		i32 772, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 712, 
		i32 27, 
		i32 u0x020000a9, 
		i32 717, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5659, 
		i32 31, 
		i32 u0x020001e3, 
		i32 5600, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6483, 
		i32 14, 
		i32 u0x02000217, 
		i32 6422, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6698, 
		i32 20, 
		i32 u0x02000224, 
		i32 6635, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4474, 
		i32 27, 
		i32 u0x020001aa, 
		i32 4422, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1044, 
		i32 26, 
		i32 u0x020000bf, 
		i32 1051, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4702, 
		i32 43, 
		i32 u0x020001b4, 
		i32 4648, 
		i32 42
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2475, 
		i32 43, 
		i32 u0x02000116, 
		i32 2477, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4000, 
		i32 31, 
		i32 u0x02000193, 
		i32 3948, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6719, 
		i32 22, 
		i32 u0x02000225, 
		i32 6652, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5148, 
		i32 34, 
		i32 u0x020001c8, 
		i32 5090, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4286, 
		i32 24, 
		i32 u0x020001a2, 
		i32 4234, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 40, 
		i32 32, 
		i32 u0x0200007d, 
		i32 39, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6139, 
		i32 19, 
		i32 u0x02000205, 
		i32 6076, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2105, 
		i32 29, 
		i32 u0x02000104, 
		i32 2117, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5455, 
		i32 31, 
		i32 u0x020001d9, 
		i32 5396, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6217, 
		i32 14, 
		i32 u0x02000209, 
		i32 6153, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 495, 
		i32 25, 
		i32 u0x0200009b, 
		i32 501, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6295, 
		i32 15, 
		i32 u0x0200020d, 
		i32 6236, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5005, 
		i32 34, 
		i32 u0x020001c2, 
		i32 4948, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2773, 
		i32 35, 
		i32 u0x02000123, 
		i32 2770, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3940, 
		i32 23, 
		i32 u0x0200017c, 
		i32 3889, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3056, 
		i32 46, 
		i32 u0x02000136, 
		i32 3051, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4155, 
		i32 23, 
		i32 u0x0200019b, 
		i32 4103, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1153, 
		i32 25, 
		i32 u0x020000ca, 
		i32 1162, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4834, 
		i32 23, 
		i32 u0x020001b7, 
		i32 4777, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1690, 
		i32 26, 
		i32 u0x020000ef, 
		i32 1694, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5406, 
		i32 23, 
		i32 u0x020001d7, 
		i32 5347, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5831, 
		i32 22, 
		i32 u0x020001f2, 
		i32 5772, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1948, 
		i32 53, 
		i32 u0x020000f9, 
		i32 1953, 
		i32 57
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5183, 
		i32 32, 
		i32 u0x020001cb, 
		i32 5124, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3268, 
		i32 23, 
		i32 u0x02000143, 
		i32 3254, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4557, 
		i32 32, 
		i32 u0x020001ad, 
		i32 4505, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2997, 
		i32 33, 
		i32 u0x02000131, 
		i32 2994, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6678, 
		i32 19, 
		i32 u0x02000222, 
		i32 6616, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5527, 
		i32 32, 
		i32 u0x020001db, 
		i32 5468, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3372, 
		i32 33, 
		i32 u0x02000147, 
		i32 3355, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5737, 
		i32 29, 
		i32 u0x020001ed, 
		i32 5678, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6804, 
		i32 16, 
		i32 u0x02000228, 
		i32 6737, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4616, 
		i32 35, 
		i32 u0x020001b0, 
		i32 4564, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5627, 
		i32 31, 
		i32 u0x020001df, 
		i32 5568, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1905, 
		i32 42, 
		i32 u0x020000f6, 
		i32 1911, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6603, 
		i32 38, 
		i32 u0x02000220, 
		i32 6541, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2519, 
		i32 26, 
		i32 u0x02000118, 
		i32 2521, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7249, 
		i32 46, 
		i32 u0x02000018, 
		i32 7260, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3791, 
		i32 30, 
		i32 u0x0200016d, 
		i32 3763, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4652, 
		i32 49, 
		i32 u0x020001b1, 
		i32 4599, 
		i32 48
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6073, 
		i32 15, 
		i32 u0x02000202, 
		i32 6010, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5691, 
		i32 25, 
		i32 u0x020001e6, 
		i32 5632, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 436, 
		i32 58, 
		i32 u0x02000097, 
		i32 438, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7081, 
		i32 34, 
		i32 u0x02000013, 
		i32 7044, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4590, 
		i32 25, 
		i32 u0x020001ae, 
		i32 4538, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6311, 
		i32 16, 
		i32 u0x0200020e, 
		i32 6252, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6773, 
		i32 30, 
		i32 u0x02000227, 
		i32 6706, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1602, 
		i32 17, 
		i32 u0x020000e9, 
		i32 1606, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3878, 
		i32 26, 
		i32 u0x0200017a, 
		i32 3822, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4052, 
		i32 31, 
		i32 u0x02000195, 
		i32 4000, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5717, 
		i32 19, 
		i32 u0x020001e8, 
		i32 5658, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2398, 
		i32 40, 
		i32 u0x02000113, 
		i32 2400, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4802, 
		i32 31, 
		i32 u0x020001b6, 
		i32 4746, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2899, 
		i32 53, 
		i32 u0x02000129, 
		i32 2895, 
		i32 56
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4209, 
		i32 28, 
		i32 u0x0200019f, 
		i32 4157, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1374, 
		i32 17, 
		i32 u0x020000db, 
		i32 1378, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7337, 
		i32 41, 
		i32 u0x0200001a, 
		i32 7348, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2439, 
		i32 35, 
		i32 u0x02000115, 
		i32 2441, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3822, 
		i32 30, 
		i32 u0x0200016f, 
		i32 3784, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6345, 
		i32 36, 
		i32 u0x02000211, 
		i32 6286, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6514, 
		i32 21, 
		i32 u0x0200021a, 
		i32 6453, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4945, 
		i32 30, 
		i32 u0x020001bf, 
		i32 4888, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3710, 
		i32 45, 
		i32 u0x02000156, 
		i32 3679, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3472, 
		i32 49, 
		i32 u0x0200014c, 
		i32 3452, 
		i32 47
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 0, 
		i32 39, 
		i32 u0x0200007b, 
		i32 0, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2210, 
		i32 44, 
		i32 u0x0200010a, 
		i32 2217, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3441, 
		i32 30, 
		i32 u0x0200014b, 
		i32 3422, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5918, 
		i32 20, 
		i32 u0x020001f7, 
		i32 5859, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5216, 
		i32 34, 
		i32 u0x020001cc, 
		i32 5157, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7146, 
		i32 34, 
		i32 u0x02000015, 
		i32 7133, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7379, 
		i32 43, 
		i32 u0x0200001c, 
		i32 7390, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4179, 
		i32 29, 
		i32 u0x0200019e, 
		i32 4127, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4533, 
		i32 23, 
		i32 u0x020001ac, 
		i32 4481, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3623, 
		i32 47, 
		i32 u0x02000153, 
		i32 3597, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6089, 
		i32 32, 
		i32 u0x02000203, 
		i32 6026, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5989, 
		i32 30, 
		i32 u0x020001fd, 
		i32 5927, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7844, 
		i32 28, 
		i32 u0x02000048, 
		i32 7677, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7116, 
		i32 29, 
		i32 u0x02000014, 
		i32 7091, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6159, 
		i32 15, 
		i32 u0x02000206, 
		i32 6096, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5040, 
		i32 40, 
		i32 u0x020001c4, 
		i32 4982, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4262, 
		i32 23, 
		i32 u0x020001a1, 
		i32 4210, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 100, 
		i32 44, 
		i32 u0x02000080, 
		i32 99, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4399, 
		i32 21, 
		i32 u0x020001a7, 
		i32 4347, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2048, 
		i32 56, 
		i32 u0x020000fc, 
		i32 2056, 
		i32 60
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1482, 
		i32 32, 
		i32 u0x020000e1, 
		i32 1486, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1299, 
		i32 33, 
		i32 u0x020000d8, 
		i32 1303, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2283, 
		i32 35, 
		i32 u0x0200010e, 
		i32 2285, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6950, 
		i32 40, 
		i32 u0x02000248, 
		i32 6883, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1772, 
		i32 25, 
		i32 u0x020000f2, 
		i32 1775, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2856, 
		i32 42, 
		i32 u0x02000126, 
		i32 2854, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4881, 
		i32 33, 
		i32 u0x020001bb, 
		i32 4824, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3292, 
		i32 36, 
		i32 u0x02000144, 
		i32 3277, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1333, 
		i32 18, 
		i32 u0x020000d9, 
		i32 1337, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4311, 
		i32 22, 
		i32 u0x020001a3, 
		i32 4259, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1667, 
		i32 22, 
		i32 u0x020000ec, 
		i32 1671, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6232, 
		i32 16, 
		i32 u0x0200020a, 
		i32 6168, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1228, 
		i32 21, 
		i32 u0x020000d1, 
		i32 1234, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4100, 
		i32 23, 
		i32 u0x02000199, 
		i32 4048, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7676, 
		i32 27, 
		i32 u0x02000030, 
		i32 7659, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3964, 
		i32 35, 
		i32 u0x02000188, 
		i32 3907, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5315, 
		i32 34, 
		i32 u0x020001cf, 
		i32 5256, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6571, 
		i32 31, 
		i32 u0x0200021f, 
		i32 6509, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1846, 
		i32 58, 
		i32 u0x020000f5, 
		i32 1848, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5560, 
		i32 35, 
		i32 u0x020001dc, 
		i32 5501, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7815, 
		i32 28, 
		i32 u0x02000044, 
		i32 7674, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2725, 
		i32 47, 
		i32 u0x02000121, 
		i32 2724, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7296, 
		i32 40, 
		i32 u0x02000019, 
		i32 7307, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2546, 
		i32 31, 
		i32 u0x02000119, 
		i32 2548, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 648, 
		i32 39, 
		i32 u0x020000a6, 
		i32 654, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2255, 
		i32 27, 
		i32 u0x0200010d, 
		i32 2257, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1276, 
		i32 22, 
		i32 u0x020000d7, 
		i32 1280, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 809, 
		i32 23, 
		i32 u0x020000ad, 
		i32 813, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7787, 
		i32 27, 
		i32 u0x02000040, 
		i32 7671, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6038, 
		i32 14, 
		i32 u0x02000200, 
		i32 5975, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 364, 
		i32 23, 
		i32 u0x02000093, 
		i32 367, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1515, 
		i32 18, 
		i32 u0x020000e3, 
		i32 1520, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1352, 
		i32 21, 
		i32 u0x020000da, 
		i32 1356, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3406, 
		i32 34, 
		i32 u0x02000149, 
		i32 3388, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5959, 
		i32 29, 
		i32 u0x020001fb, 
		i32 5899, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7646, 
		i32 29, 
		i32 u0x0200002c, 
		i32 7656, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 567, 
		i32 29, 
		i32 u0x020000a2, 
		i32 573, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3549, 
		i32 31, 
		i32 u0x02000150, 
		i32 3526, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 597, 
		i32 23, 
		i32 u0x020000a4, 
		i32 603, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3522, 
		i32 26, 
		i32 u0x0200014f, 
		i32 3500, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1179, 
		i32 24, 
		i32 u0x020000cc, 
		i32 1187, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4084, 
		i32 15, 
		i32 u0x02000197, 
		i32 4032, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4915, 
		i32 29, 
		i32 u0x020001bd, 
		i32 4858, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7009, 
		i32 42, 
		i32 u0x02000004, 
		i32 6943, 
		i32 59
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4238, 
		i32 23, 
		i32 u0x020001a0, 
		i32 4186, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1580, 
		i32 21, 
		i32 u0x020000e7, 
		i32 1584, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5767, 
		i32 50, 
		i32 u0x020001ef, 
		i32 5708, 
		i32 50
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2706, 
		i32 18, 
		i32 u0x02000120, 
		i32 2706, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 740, 
		i32 27, 
		i32 u0x020000ab, 
		i32 744, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7181, 
		i32 27, 
		i32 u0x02000016, 
		i32 7180, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6268, 
		i32 26, 
		i32 u0x0200020c, 
		i32 6209, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7544, 
		i32 38, 
		i32 u0x02000020, 
		i32 7557, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7873, 
		i32 28, 
		i32 u0x0200004b, 
		i32 7680, 
		i32 36
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2809, 
		i32 46, 
		i32 u0x02000125, 
		i32 2804, 
		i32 49
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3671, 
		i32 38, 
		i32 u0x02000154, 
		i32 3643, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7934, 
		i32 24, 
		i32 u0x02000095, 
		i32 7757, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5596, 
		i32 30, 
		i32 u0x020001dd, 
		i32 5537, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7902, 
		i32 31, 
		i32 u0x0200004c, 
		i32 7717, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3193, 
		i32 74, 
		i32 u0x0200013b, 
		i32 3182, 
		i32 71
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1016, 
		i32 27, 
		i32 u0x020000be, 
		i32 1023, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3031, 
		i32 24, 
		i32 u0x02000133, 
		i32 3027, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2578, 
		i32 55, 
		i32 u0x0200011a, 
		i32 2580, 
		i32 54
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4444, 
		i32 29, 
		i32 u0x020001a9, 
		i32 4392, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3853, 
		i32 24, 
		i32 u0x02000178, 
		i32 3802, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1071, 
		i32 35, 
		i32 u0x020000c3, 
		i32 1077, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 543, 
		i32 23, 
		i32 u0x020000a1, 
		i32 549, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4746, 
		i32 55, 
		i32 u0x020001b5, 
		i32 4691, 
		i32 54
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6910, 
		i32 39, 
		i32 u0x0200022d, 
		i32 6843, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6461, 
		i32 21, 
		i32 u0x02000215, 
		i32 6400, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1434, 
		i32 17, 
		i32 u0x020000df, 
		i32 1438, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2670, 
		i32 35, 
		i32 u0x0200011f, 
		i32 2670, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5385, 
		i32 20, 
		i32 u0x020001d6, 
		i32 5326, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 228, 
		i32 47, 
		i32 u0x0200008a, 
		i32 230, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 860, 
		i32 25, 
		i32 u0x020000b1, 
		i32 864, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 688, 
		i32 23, 
		i32 u0x020000a7, 
		i32 694, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 886, 
		i32 22, 
		i32 u0x020000b2, 
		i32 890, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4334, 
		i32 31, 
		i32 u0x020001a5, 
		i32 4282, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7583, 
		i32 37, 
		i32 u0x02000021, 
		i32 7597, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2953, 
		i32 22, 
		i32 u0x0200012f, 
		i32 2952, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7052, 
		i32 28, 
		i32 u0x02000010, 
		i32 7003, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3581, 
		i32 41, 
		i32 u0x02000151, 
		i32 3557, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4502, 
		i32 30, 
		i32 u0x020001ab, 
		i32 4450, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5487, 
		i32 39, 
		i32 u0x020001da, 
		i32 5428, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1620, 
		i32 17, 
		i32 u0x020000ea, 
		i32 1624, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1204, 
		i32 23, 
		i32 u0x020000ce, 
		i32 1211, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2173, 
		i32 36, 
		i32 u0x02000109, 
		i32 2185, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 833, 
		i32 26, 
		i32 u0x020000af, 
		i32 837, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6053, 
		i32 19, 
		i32 u0x02000201, 
		i32 5990, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5854, 
		i32 23, 
		i32 u0x020001f3, 
		i32 5795, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 957, 
		i32 58, 
		i32 u0x020000b8, 
		i32 960, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1717, 
		i32 54, 
		i32 u0x020000f0, 
		i32 1721, 
		i32 53
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5939, 
		i32 19, 
		i32 u0x020001f9, 
		i32 5880, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4366, 
		i32 32, 
		i32 u0x020001a6, 
		i32 4314, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6821, 
		i32 38, 
		i32 u0x0200022a, 
		i32 6754, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6249, 
		i32 18, 
		i32 u0x0200020b, 
		i32 6185, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 276, 
		i32 58, 
		i32 u0x0200008d, 
		i32 277, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1798, 
		i32 47, 
		i32 u0x020000f3, 
		i32 1801, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6642, 
		i32 35, 
		i32 u0x02000221, 
		i32 6580, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 201, 
		i32 26, 
		i32 u0x02000089, 
		i32 203, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 73, 
		i32 26, 
		i32 u0x0200007f, 
		i32 72, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5251, 
		i32 33, 
		i32 u0x020001cd, 
		i32 5192, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7496, 
		i32 47, 
		i32 u0x0200001f, 
		i32 7511, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 621, 
		i32 26, 
		i32 u0x020000a5, 
		i32 627, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3329, 
		i32 42, 
		i32 u0x02000145, 
		i32 3313, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1452, 
		i32 29, 
		i32 u0x020000e0, 
		i32 1456, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4032, 
		i32 19, 
		i32 u0x02000194, 
		i32 3980, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3155, 
		i32 37, 
		i32 u0x0200013a, 
		i32 3146, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6199, 
		i32 17, 
		i32 u0x02000208, 
		i32 6135, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6402, 
		i32 29, 
		i32 u0x02000213, 
		i32 6341, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2976, 
		i32 20, 
		i32 u0x02000130, 
		i32 2974, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 909, 
		i32 47, 
		i32 u0x020000b3, 
		i32 913, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4976, 
		i32 28, 
		i32 u0x020001c1, 
		i32 4919, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7209, 
		i32 39, 
		i32 u0x02000017, 
		i32 7220, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6328, 
		i32 16, 
		i32 u0x02000210, 
		i32 6269, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6382, 
		i32 19, 
		i32 u0x02000212, 
		i32 6321, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5285, 
		i32 29, 
		i32 u0x020001ce, 
		i32 5226, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6742, 
		i32 30, 
		i32 u0x02000226, 
		i32 6675, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5350, 
		i32 34, 
		i32 u0x020001d2, 
		i32 5291, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1107, 
		i32 22, 
		i32 u0x020000c4, 
		i32 1118, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 335, 
		i32 28, 
		i32 u0x02000092, 
		i32 340, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2634, 
		i32 35, 
		i32 u0x0200011d, 
		i32 2635, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2319, 
		i32 34, 
		i32 u0x02000110, 
		i32 2321, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7731, 
		i32 27, 
		i32 u0x02000038, 
		i32 7665, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 521, 
		i32 21, 
		i32 u0x020000a0, 
		i32 527, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6536, 
		i32 34, 
		i32 u0x0200021e, 
		i32 6474, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3905, 
		i32 34, 
		i32 u0x0200017b, 
		i32 3854, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1250, 
		i32 25, 
		i32 u0x020000d4, 
		i32 1255, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2354, 
		i32 43, 
		i32 u0x02000111, 
		i32 2356, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7423, 
		i32 35, 
		i32 u0x0200001d, 
		i32 7434, 
		i32 37
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2002, 
		i32 45, 
		i32 u0x020000fa, 
		i32 2011, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5898, 
		i32 19, 
		i32 u0x020001f6, 
		i32 5839, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 145, 
		i32 55, 
		i32 u0x02000084, 
		i32 143, 
		i32 59
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 7704, 
		i32 26, 
		i32 u0x02000034, 
		i32 7662, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1392, 
		i32 16, 
		i32 u0x020000dc, 
		i32 1396, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6498, 
		i32 15, 
		i32 u0x02000219, 
		i32 6437, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1409, 
		i32 24, 
		i32 u0x020000dd, 
		i32 1413, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4421, 
		i32 22, 
		i32 u0x020001a8, 
		i32 4369, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 7459, 
		i32 36, 
		i32 u0x0200001e, 
		i32 7472, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6860, 
		i32 27, 
		i32 u0x0200022b, 
		i32 6793, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6175, 
		i32 23, 
		i32 u0x02000207, 
		i32 6112, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1130, 
		i32 22, 
		i32 u0x020000c7, 
		i32 1140, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1638, 
		i32 28, 
		i32 u0x020000eb, 
		i32 1642, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1534, 
		i32 45, 
		i32 u0x020000e4, 
		i32 1539, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4858, 
		i32 22, 
		i32 u0x020001b8, 
		i32 4801, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 388, 
		i32 47, 
		i32 u0x02000094, 
		i32 391, 
		i32 46
	}
], align 4

@java_type_names = dso_local local_unnamed_addr constant [7781 x i8] c"javax/microedition/khronos/opengles/GL\00android/database/DataSetObserver\00android/widget/AbsListView\00android/widget/AbsListView$OnScrollListener\00mono/android/widget/AbsListView_OnScrollListenerImplementor\00android/widget/AdapterView\00android/widget/AdapterView$OnItemClickListener\00mono/android/widget/AdapterView_OnItemClickListenerImplementor\00android/widget/BaseAdapter\00android/widget/TextView\00android/widget/TextView$OnEditorActionListener\00mono/android/widget/TextView_OnEditorActionListenerImplementor\00android/widget/AbsSeekBar\00android/widget/Button\00android/widget/CheckBox\00android/widget/CompoundButton\00android/widget/EditText\00android/widget/FrameLayout\00android/widget/FrameLayout$LayoutParams\00android/widget/Adapter\00android/widget/ListAdapter\00android/widget/LinearLayout\00android/widget/LinearLayout$LayoutParams\00android/widget/ListView\00android/widget/ProgressBar\00android/widget/ScrollView\00android/widget/SeekBar\00android/widget/SeekBar$OnSeekBarChangeListener\00mono/android/widget/SeekBar_OnSeekBarChangeListenerImplementor\00android/util/DisplayMetrics\00android/util/AttributeSet\00mono/android/text/TextWatcherImplementor\00android/text/Editable\00android/text/GetChars\00android/text/InputFilter\00android/text/NoCopySpan\00android/text/Spannable\00android/text/Spanned\00android/text/TextWatcher\00android/text/TextUtils\00android/text/TextUtils$TruncateAt\00android/os/Handler\00android/os/BaseBundle\00android/os/Binder\00android/os/Build\00android/os/Build$VERSION\00android/os/Bundle\00android/os/CancellationSignal\00android/os/IBinder$DeathRecipient\00android/os/IBinder\00android/os/IBinder$FrozenStateChangeCallback\00android/os/IInterface\00android/os/Looper\00android/os/Parcel\00android/os/PersistableBundle\00android/os/SystemClock\00android/media/AudioManager\00android/media/AudioManager$OnAudioFocusChangeListener\00android/media/MediaPlayer\00android/media/MediaPlayer$OnCompletionListener\00mono/android/media/MediaPlayer_OnCompletionListenerImplementor\00android/media/MediaPlayer$OnErrorListener\00mono/android/media/MediaPlayer_OnErrorListenerImplementor\00android/media/MediaPlayer$OnPreparedListener\00mono/android/media/MediaPlayer_OnPreparedListenerImplementor\00android/media/AudioAttributes\00android/media/AudioAttributes$Builder\00android/media/AudioFocusRequest\00android/media/AudioFocusRequest$Builder\00android/media/MediaMetadata\00android/media/MediaMetadata$Builder\00android/media/session/MediaSession\00android/media/session/MediaSession$Callback\00android/media/session/MediaSession$Token\00android/media/session/PlaybackState\00android/media/session/PlaybackState$Builder\00android/animation/Animator\00android/animation/ValueAnimator\00android/animation/ValueAnimator$AnimatorUpdateListener\00android/animation/TimeInterpolator\00android/animation/StateListAnimator\00android/view/View\00android/view/View$OnApplyWindowInsetsListener\00android/view/View$OnClickListener\00mono/android/view/View_OnClickListenerImplementor\00android/view/View$OnLayoutChangeListener\00mono/android/view/View_OnLayoutChangeListenerImplementor\00android/view/KeyEvent\00android/view/Window\00android/view/ContextThemeWrapper\00android/view/InputEvent\00android/view/WindowInsetsAnimationController\00android/view/WindowInsetsAnimationControlListener\00android/view/WindowInsetsController\00android/view/WindowInsetsController$OnControllableInsetsChangedListener\00android/view/ViewGroup\00android/view/ViewGroup$LayoutParams\00android/view/ViewGroup$MarginLayoutParams\00android/view/ViewOutlineProvider\00android/view/ViewPropertyAnimator\00android/view/ViewTreeObserver\00android/view/ViewTreeObserver$OnPreDrawListener\00android/view/WindowInsets\00android/view/WindowInsets$Type\00android/view/animation/BaseInterpolator\00android/view/animation/DecelerateInterpolator\00android/view/animation/Interpolator\00android/view/inputmethod/InputMethodManager\00mono/android/runtime/InputStreamAdapter\00java/util/Collection\00java/util/HashMap\00java/util/ArrayList\00mono/android/runtime/JavaObject\00android/runtime/JavaProxyThrowable\00java/util/HashSet\00mono/android/runtime/OutputStreamAdapter\00android/net/ConnectivityManager\00android/net/Network\00android/net/NetworkCapabilities\00android/net/Uri\00android/graphics/Bitmap\00android/graphics/Bitmap$Config\00android/graphics/Canvas\00android/graphics/BitmapShader\00android/graphics/ColorFilter\00android/graphics/Insets\00android/graphics/Matrix\00android/graphics/Outline\00android/graphics/Paint\00android/graphics/RadialGradient\00android/graphics/RecordingCanvas\00android/graphics/Rect\00android/graphics/RectF\00android/graphics/RenderEffect\00android/graphics/RenderNode\00android/graphics/RuntimeShader\00android/graphics/Shader\00android/graphics/Shader$TileMode\00android/graphics/Typeface\00android/graphics/drawable/Drawable\00android/graphics/drawable/Drawable$ConstantState\00android/graphics/drawable/GradientDrawable\00android/graphics/drawable/GradientDrawable$Orientation\00android/graphics/drawable/Icon\00android/content/Context\00android/content/Intent\00android/content/BroadcastReceiver\00android/content/ComponentName\00android/content/ContextWrapper\00android/content/IntentFilter\00android/content/ServiceConnection\00android/content/SharedPreferences$Editor\00android/content/SharedPreferences$OnSharedPreferenceChangeListener\00android/content/SharedPreferences\00android/content/res/AssetManager\00android/content/res/ColorStateList\00android/content/res/Configuration\00android/content/res/Resources\00android/content/pm/ApplicationInfo\00android/content/pm/PackageItemInfo\00android/app/Activity\00android/app/Application\00android/app/Notification\00android/app/Notification$Action\00android/app/Notification$Action$Builder\00android/app/Notification$Builder\00android/app/Notification$MediaStyle\00android/app/Notification$Style\00android/app/NotificationManager\00android/app/NotificationChannel\00android/app/PendingIntent\00android/app/Service\00java/nio/channels/FileChannel\00java/nio/channels/spi/AbstractInterruptibleChannel\00java/io/File\00java/io/FileDescriptor\00java/io/FileInputStream\00java/io/InputStream\00java/io/IOException\00java/io/OutputStream\00java/util/Iterator\00java/util/function/Consumer\00java/util/concurrent/Executor\00java/lang/Boolean\00java/lang/Byte\00java/lang/Character\00java/lang/Class\00java/lang/ClassNotFoundException\00java/lang/Double\00java/lang/Exception\00java/lang/Float\00java/lang/CharSequence\00java/lang/Integer\00java/lang/Long\00java/lang/Object\00mono/java/lang/Runnable\00java/lang/RuntimeException\00java/lang/Short\00java/lang/String\00java/lang/Thread\00mono/java/lang/RunnableImplementor\00java/lang/Throwable\00java/lang/AbstractMethodError\00java/lang/ClassCastException\00java/lang/ClassLoader\00java/lang/Enum\00java/lang/Error\00java/lang/Appendable\00java/lang/IllegalArgumentException\00java/lang/IllegalStateException\00java/lang/IncompatibleClassChangeError\00java/lang/IndexOutOfBoundsException\00java/lang/Runnable\00java/lang/System\00java/lang/LinkageError\00java/lang/NoClassDefFoundError\00java/lang/NullPointerException\00java/lang/Number\00java/lang/ReflectiveOperationException\00java/lang/StackTraceElement\00java/lang/ThreadGroup\00java/lang/UnsupportedOperationException\00mono/android/TypeManager\00crc6490d40a648f97dcb7/MainActivity\00crc6490d40a648f97dcb7/MainActivity_DrawerAnimUpdateListener\00crc64fe227da975346f16/LiquidBackdropView\00crc64fe227da975346f16/LiquidBackdropController\00crc64fe227da975346f16/LiquidGlassDrawable\00crc64fe227da975346f16/LiquidTrackGlassDrawable\00crc64fe227da975346f16/MiniSoundWaveView\00crc64ab839d45c90b5243/WaveServiceBinder\00crc64ab839d45c90b5243/WaveMediaSessionCallback\00crc64ab839d45c90b5243/NoisyAudioReceiver\00crc64ab839d45c90b5243/WavePlaybackService\00crc64ab839d45c90b5243/WaveServiceConnection\00crc6401c8198bfcb5b697/TrackViewHolder\00crc6401c8198bfcb5b697/TrackListAdapter\00crc6462e1a4495c66822b/SystemBarInsetsListener\00crc648d16e676755fb231/ArtistListAdapter\00crc648d16e676755fb231/ArtistViewHolder\00[Ljava/lang/Object;\00[Z\00[B\00[C\00[S\00[I\00[J\00[F\00[D\00net/dot/jni/internal/JavaProxyObject\00net/dot/jni/internal/JavaProxyThrowable\00net/dot/jni/ManagedPeer\00", align 1

@java_type_names_size = dso_local local_unnamed_addr constant i64 7781, align 8

@managed_type_names = dso_local local_unnamed_addr constant [11155 x i8] c"Javax.Microedition.Khronos.Opengles.IGL\00Android.Database.DataSetObserver\00Android.Widget.AbsListView\00Android.Widget.AbsListView+IOnScrollListener\00Android.Widget.AbsListView+IOnScrollListenerImplementor\00Android.Widget.AdapterView\00Android.Widget.AdapterView+IOnItemClickListener\00Android.Widget.AdapterView+IOnItemClickListenerImplementor\00Android.Widget.BaseAdapter`1\00Android.Widget.TextView\00Android.Widget.TextView+IOnEditorActionListener\00Android.Widget.TextView+IOnEditorActionListenerImplementor\00Android.Widget.AbsSeekBar\00Android.Widget.Button\00Android.Widget.CheckBox\00Android.Widget.CompoundButton\00Android.Widget.EditText\00Android.Widget.FrameLayout\00Android.Widget.FrameLayout+LayoutParams\00Android.Widget.IAdapter\00Android.Widget.IListAdapter\00Android.Widget.LinearLayout\00Android.Widget.LinearLayout+LayoutParams\00Android.Widget.ListView\00Android.Widget.ProgressBar\00Android.Widget.ScrollView\00Android.Widget.SeekBar\00Android.Widget.SeekBar+IOnSeekBarChangeListener\00Android.Widget.SeekBar+IOnSeekBarChangeListenerImplementor\00Android.Util.DisplayMetrics\00Android.Util.IAttributeSet\00Android.Text.TextWatcherImplementor\00Android.Text.IEditable\00Android.Text.IGetChars\00Android.Text.IInputFilter\00Android.Text.INoCopySpan\00Android.Text.ISpannable\00Android.Text.ISpanned\00Android.Text.ITextWatcher\00Android.Text.TextUtils\00Android.Text.TextUtils+TruncateAt\00Android.OS.Handler\00Android.OS.BaseBundle\00Android.OS.Binder\00Android.OS.Build\00Android.OS.Build+VERSION\00Android.OS.Bundle\00Android.OS.CancellationSignal\00Android.OS.IBinderDeathRecipient\00Android.OS.IBinder\00Android.OS.IBinder+IFrozenStateChangeCallback\00Android.OS.IInterface\00Android.OS.Looper\00Android.OS.Parcel\00Android.OS.PersistableBundle\00Android.OS.SystemClock\00Android.Media.AudioManager\00Android.Media.AudioManager+IOnAudioFocusChangeListener\00Android.Media.MediaPlayer\00Android.Media.MediaPlayer+IOnCompletionListener\00Android.Media.MediaPlayer+IOnCompletionListenerImplementor\00Android.Media.MediaPlayer+IOnErrorListener\00Android.Media.MediaPlayer+IOnErrorListenerImplementor\00Android.Media.MediaPlayer+IOnPreparedListener\00Android.Media.MediaPlayer+IOnPreparedListenerImplementor\00Android.Media.AudioAttributes\00Android.Media.AudioAttributes+Builder\00Android.Media.AudioFocusRequestClass\00Android.Media.AudioFocusRequestClass+Builder\00Android.Media.MediaMetadata\00Android.Media.MediaMetadata+Builder\00Android.Media.Session.MediaSession\00Android.Media.Session.MediaSession+Callback\00Android.Media.Session.MediaSession+Token\00Android.Media.Session.PlaybackState\00Android.Media.Session.PlaybackState+Builder\00Android.Animation.Animator\00Android.Animation.ValueAnimator\00Android.Animation.ValueAnimator+IAnimatorUpdateListener\00Android.Animation.ITimeInterpolator\00Android.Animation.StateListAnimator\00Android.Views.View\00Android.Views.View+IOnApplyWindowInsetsListener\00Android.Views.View+IOnClickListener\00Android.Views.View+IOnClickListenerImplementor\00Android.Views.View+IOnLayoutChangeListener\00Android.Views.View+IOnLayoutChangeListenerImplementor\00Android.Views.KeyEvent\00Android.Views.Window\00Android.Views.ContextThemeWrapper\00Android.Views.InputEvent\00Android.Views.IWindowInsetsAnimationController\00Android.Views.IWindowInsetsAnimationControlListener\00Android.Views.IWindowInsetsController\00Android.Views.IWindowInsetsController+IOnControllableInsetsChangedListener\00Android.Views.ViewGroup\00Android.Views.ViewGroup+LayoutParams\00Android.Views.ViewGroup+MarginLayoutParams\00Android.Views.ViewOutlineProvider\00Android.Views.ViewPropertyAnimator\00Android.Views.ViewTreeObserver\00Android.Views.ViewTreeObserver+IOnPreDrawListener\00Android.Views.WindowInsets\00Android.Views.WindowInsets+Type\00Android.Views.Animations.BaseInterpolator\00Android.Views.Animations.DecelerateInterpolator\00Android.Views.Animations.IInterpolator\00Android.Views.InputMethods.InputMethodManager\00Android.Runtime.InputStreamAdapter\00Android.Runtime.JavaCollection\00Android.Runtime.JavaDictionary\00Android.Runtime.JavaList\00Android.Runtime.JavaObject\00Android.Runtime.JavaProxyThrowable\00Android.Runtime.JavaSet\00Android.Runtime.OutputStreamAdapter\00Android.Net.ConnectivityManager\00Android.Net.Network\00Android.Net.NetworkCapabilities\00Android.Net.Uri\00Android.Graphics.Bitmap\00Android.Graphics.Bitmap+Config\00Android.Graphics.Canvas\00Android.Graphics.BitmapShader\00Android.Graphics.ColorFilter\00Android.Graphics.Insets\00Android.Graphics.Matrix\00Android.Graphics.Outline\00Android.Graphics.Paint\00Android.Graphics.RadialGradient\00Android.Graphics.RecordingCanvas\00Android.Graphics.Rect\00Android.Graphics.RectF\00Android.Graphics.RenderEffect\00Android.Graphics.RenderNode\00Android.Graphics.RuntimeShader\00Android.Graphics.Shader\00Android.Graphics.Shader+TileMode\00Android.Graphics.Typeface\00Android.Graphics.Drawables.Drawable\00Android.Graphics.Drawables.Drawable+ConstantState\00Android.Graphics.Drawables.GradientDrawable\00Android.Graphics.Drawables.GradientDrawable+Orientation\00Android.Graphics.Drawables.Icon\00Android.Content.Context\00Android.Content.Intent\00Android.Content.BroadcastReceiver\00Android.Content.ComponentName\00Android.Content.ContextWrapper\00Android.Content.IntentFilter\00Android.Content.IServiceConnection\00Android.Content.ISharedPreferencesEditor\00Android.Content.ISharedPreferencesOnSharedPreferenceChangeListener\00Android.Content.ISharedPreferences\00Android.Content.Res.AssetManager\00Android.Content.Res.ColorStateList\00Android.Content.Res.Configuration\00Android.Content.Res.Resources\00Android.Content.PM.ApplicationInfo\00Android.Content.PM.PackageItemInfo\00Android.App.Activity\00Android.App.Application\00Android.App.Notification\00Android.App.Notification+Action\00Android.App.Notification+Action+Builder\00Android.App.Notification+Builder\00Android.App.Notification+MediaStyle\00Android.App.Notification+Style\00Android.App.NotificationManager\00Android.App.NotificationChannel\00Android.App.PendingIntent\00Android.App.Service\00Java.Nio.Channels.FileChannel\00Java.Nio.Channels.Spi.AbstractInterruptibleChannel\00Java.IO.File\00Java.IO.FileDescriptor\00Java.IO.FileInputStream\00Java.IO.InputStream\00Java.IO.IOException\00Java.IO.OutputStream\00Java.Util.IIterator\00Java.Util.Functions.IConsumer\00Java.Util.Concurrent.IExecutor\00Java.Lang.Boolean\00Java.Lang.Byte\00Java.Lang.Character\00Java.Lang.Class\00Java.Lang.ClassNotFoundException\00Java.Lang.Double\00Java.Lang.Exception\00Java.Lang.Float\00Java.Lang.ICharSequence\00Java.Lang.Integer\00Java.Lang.Long\00Java.Lang.Object\00Java.Lang.Runnable\00Java.Lang.RuntimeException\00Java.Lang.Short\00Java.Lang.String\00Java.Lang.Thread\00Java.Lang.Thread+RunnableImplementor\00Java.Lang.Throwable\00Java.Lang.AbstractMethodError\00Java.Lang.ClassCastException\00Java.Lang.ClassLoader\00Java.Lang.Enum\00Java.Lang.Error\00Java.Lang.IAppendable\00Java.Lang.IllegalArgumentException\00Java.Lang.IllegalStateException\00Java.Lang.IncompatibleClassChangeError\00Java.Lang.IndexOutOfBoundsException\00Java.Lang.IRunnable\00Java.Lang.JavaSystem\00Java.Lang.LinkageError\00Java.Lang.NoClassDefFoundError\00Java.Lang.NullPointerException\00Java.Lang.Number\00Java.Lang.ReflectiveOperationException\00Java.Lang.StackTraceElement\00Java.Lang.ThreadGroup\00Java.Lang.UnsupportedOperationException\00Java.Interop.TypeManager+JavaTypeManager\00Wave.MainActivity\00Wave.MainActivity+DrawerAnimUpdateListener\00Wave.Code.LiquidBackdropView\00Wave.Code.LiquidBackdropController\00Wave.Code.LiquidGlassDrawable\00Wave.Code.LiquidTrackGlassDrawable\00Wave.Code.MiniSoundWaveView\00Wave.Code.WaveService.WaveServiceBinder\00Wave.Code.WaveService.WaveMediaSessionCallback\00Wave.Code.WaveService.NoisyAudioReceiver\00Wave.Code.WaveService.WavePlaybackService\00Wave.Code.WaveService.WaveServiceConnection\00Wave.Code.TrackCode.TrackViewHolder\00Wave.Code.TrackCode.TrackListAdapter\00Wave.Code.SystemBarCode.SystemBarInsetsListener\00Wave.Code.ArtistCode.ArtistListAdapter\00Wave.Code.ArtistCode.ArtistViewHolder\00Java.Interop.JavaArray`1\00Java.Interop.JavaBooleanArray\00Java.Interop.JavaSByteArray\00Java.Interop.JavaCharArray\00Java.Interop.JavaInt16Array\00Java.Interop.JavaInt32Array\00Java.Interop.JavaInt64Array\00Java.Interop.JavaSingleArray\00Java.Interop.JavaDoubleArray\00Java.Interop.JavaProxyObject\00Java.Interop.JavaProxyThrowable\00Java.Interop.ManagedPeer\00Javax.Microedition.Khronos.Opengles.IGLInvoker\00Android.Database.DataSetObserverInvoker\00Android.Widget.AbsListView/IOnScrollListenerInvoker\00Android.Widget.AbsListViewInvoker\00Android.Widget.AdapterView/IOnItemClickListenerInvoker\00Android.Widget.AdapterView`1\00Android.Widget.TextView/IOnEditorActionListenerInvoker\00Android.Widget.AbsSeekBarInvoker\00Android.Widget.AdapterViewInvoker\00Android.Widget.BaseAdapter\00Android.Widget.BaseAdapterInvoker\00Android.Widget.CompoundButtonInvoker\00Android.Widget.IAdapterInvoker\00Android.Widget.IListAdapterInvoker\00Android.Widget.SeekBar/IOnSeekBarChangeListenerInvoker\00Android.Util.IAttributeSetInvoker\00Android.Text.IEditableInvoker\00Android.Text.IGetCharsInvoker\00Android.Text.IInputFilterInvoker\00Android.Text.INoCopySpanInvoker\00Android.Text.ISpannableInvoker\00Android.Text.ISpannedInvoker\00Android.Text.ITextWatcherInvoker\00Android.OS.IBinderDeathRecipientInvoker\00Android.OS.IBinder/IFrozenStateChangeCallbackInvoker\00Android.OS.IBinderInvoker\00Android.OS.IInterfaceInvoker\00Android.Media.AudioManager/IOnAudioFocusChangeListenerInvoker\00Android.Media.MediaPlayer/IOnCompletionListenerInvoker\00Android.Media.MediaPlayer/IOnErrorListenerInvoker\00Android.Media.MediaPlayer/IOnPreparedListenerInvoker\00Android.Media.Session.MediaSession/CallbackInvoker\00Android.Animation.ValueAnimator/IAnimatorUpdateListenerInvoker\00Android.Animation.AnimatorInvoker\00Android.Animation.ITimeInterpolatorInvoker\00Android.Views.View/IOnApplyWindowInsetsListenerInvoker\00Android.Views.View/IOnClickListenerInvoker\00Android.Views.View/IOnLayoutChangeListenerInvoker\00Android.Views.InputEventInvoker\00Android.Views.IWindowInsetsAnimationControllerInvoker\00Android.Views.IWindowInsetsAnimationControlListenerInvoker\00Android.Views.IWindowInsetsController/IOnControllableInsetsChangedListenerInvoker\00Android.Views.IWindowInsetsControllerInvoker\00Android.Views.ViewGroupInvoker\00Android.Views.ViewOutlineProviderInvoker\00Android.Views.ViewTreeObserver/IOnPreDrawListenerInvoker\00Android.Views.WindowInvoker\00Android.Views.Animations.BaseInterpolatorInvoker\00Android.Views.Animations.IInterpolatorInvoker\00Android.Runtime.JavaCollection`1\00Android.Runtime.JavaDictionary`2\00Android.Runtime.JavaList`1\00Android.Runtime.JavaSet`1\00Android.Net.UriInvoker\00Android.Graphics.Drawables.Drawable/ConstantStateInvoker\00Android.Graphics.Drawables.DrawableInvoker\00Android.Content.BroadcastReceiverInvoker\00Android.Content.ContextInvoker\00Android.Content.IServiceConnectionInvoker\00Android.Content.ISharedPreferencesEditorInvoker\00Android.Content.ISharedPreferencesOnSharedPreferenceChangeListenerInvoker\00Android.Content.ISharedPreferencesInvoker\00Android.App.Notification/StyleInvoker\00Android.App.ServiceInvoker\00Java.Nio.Channels.FileChannelInvoker\00Java.Nio.Channels.Spi.AbstractInterruptibleChannelInvoker\00Java.IO.InputStreamInvoker\00Java.IO.OutputStreamInvoker\00Java.Util.IIteratorInvoker\00Java.Util.Functions.IConsumerInvoker\00Java.Util.Concurrent.IExecutorInvoker\00Java.Lang.ClassLoaderInvoker\00Java.Lang.EnumInvoker\00Java.Lang.IAppendableInvoker\00Java.Lang.ICharSequenceInvoker\00Java.Lang.IRunnableInvoker\00Java.Lang.NumberInvoker\00Java.Interop.JavaException\00Java.Interop.JavaObject\00Java.Interop.JavaPrimitiveArray`1\00Java.Interop.JavaObjectArray`1\00", align 1

@managed_assembly_names = dso_local local_unnamed_addr constant [31 x i8] c"Mono.Android\00Wave\00Java.Interop\00", align 1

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
