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

@java_type_count = dso_local local_unnamed_addr constant i32 223, align 4

@managed_to_java_map = dso_local local_unnamed_addr global [3 x %struct.TypeMapModule] [
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0x44, i8 u0x9a, i8 u0x2a, i8 u0x6f, i8 u0x9a, i8 u0x44, i8 u0x5f, i8 u0x40, i8 u0x99, i8 u0x76, i8 u0x02, i8 u0x1a, i8 u0x20, i8 u0x80, i8 u0xbc, i8 u0xa2 ], 
		i32 14, 
		i32 2, 
		i32 0, 
		i32 12, 
		i32 0, 
		i32 0
	},
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0xa8, i8 u0xf1, i8 u0x1e, i8 u0x20, i8 u0xa6, i8 u0xb6, i8 u0x7e, i8 u0x42, i8 u0xbd, i8 u0xd6, i8 u0x2a, i8 u0x42, i8 u0xbc, i8 u0x1f, i8 u0x3a, i8 u0x7f ], 
		i32 202, 
		i32 72, 
		i32 13, 
		i32 12, 
		i32 14, 
		i32 2
	},
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0xec, i8 u0x7b, i8 u0x1e, i8 u0x1b, i8 u0x81, i8 u0xa0, i8 u0x1d, i8 u0x42, i8 u0xa3, i8 u0x46, i8 u0x34, i8 u0xe5, i8 u0xf6, i8 u0x8d, i8 u0xe5, i8 u0x16 ], 
		i32 9, 
		i32 0, 
		i32 26, 
		i32 4, 
		i32 216, 
		i32 4294967295
	}
], align 4

@java_to_managed_hashes = dso_local local_unnamed_addr constant [223 x i32] [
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
	i32 u0x1d745c22,
	i32 u0x1e1c4c5b,
	i32 u0x1f7b8980,
	i32 u0x20e3cb88,
	i32 u0x210ffdd5,
	i32 u0x2196504d,
	i32 u0x21eb4e1a,
	i32 u0x23c55b80,
	i32 u0x244acfb7,
	i32 u0x2610b9a6,
	i32 u0x26323e1f,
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
	i32 u0x351b11ea,
	i32 u0x37986ac9,
	i32 u0x39af8509,
	i32 u0x3ad2a434,
	i32 u0x3b6c522d,
	i32 u0x3d1ef4cf,
	i32 u0x3e2cfcbb,
	i32 u0x404de8e5,
	i32 u0x40e69ffa,
	i32 u0x42226f3d,
	i32 u0x4267a12c,
	i32 u0x42806e97,
	i32 u0x428e37c5,
	i32 u0x42cae181,
	i32 u0x44928ac8,
	i32 u0x452d91ee,
	i32 u0x45c3b637,
	i32 u0x45c5f0b6,
	i32 u0x46f0a5ce,
	i32 u0x48536afc,
	i32 u0x48cf7201,
	i32 u0x4909eb21,
	i32 u0x49903b91,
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
	i32 u0x59ebe6b7,
	i32 u0x5b789b20,
	i32 u0x5b99f603,
	i32 u0x5c46cf0f,
	i32 u0x5c9a0f47,
	i32 u0x5ce3f665,
	i32 u0x5eb0453f,
	i32 u0x63b0cfdc,
	i32 u0x645f18d1,
	i32 u0x680d5870,
	i32 u0x68538a60,
	i32 u0x685e40dc,
	i32 u0x68d012ac,
	i32 u0x692713e9,
	i32 u0x6cbd2df6,
	i32 u0x6d56297c,
	i32 u0x6d7701d7,
	i32 u0x736e6141,
	i32 u0x73c423e9,
	i32 u0x73e6a4f4,
	i32 u0x788f1d7c,
	i32 u0x78e14755,
	i32 u0x78e40c60,
	i32 u0x7910ab78,
	i32 u0x7afe67cd,
	i32 u0x7b24506e,
	i32 u0x7b65541c,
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
	i32 u0x9a0c6a88,
	i32 u0x9a2c87bb,
	i32 u0x9a3488bc,
	i32 u0x9aa1992c,
	i32 u0x9c57601c,
	i32 u0x9f14e862,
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
	i32 u0xaa99d9c0,
	i32 u0xaac24ab0,
	i32 u0xab0ae324,
	i32 u0xabc0e774,
	i32 u0xade8bd07,
	i32 u0xae1c3dfa,
	i32 u0xaeeaa2ba,
	i32 u0xb2c0b546,
	i32 u0xb37f9d6a,
	i32 u0xb6a2eec6,
	i32 u0xb7da8da0,
	i32 u0xbad5f99a,
	i32 u0xbb416ba1,
	i32 u0xbd11d918,
	i32 u0xbe62cc39,
	i32 u0xc10f80fd,
	i32 u0xc20acd27,
	i32 u0xc260d6c3,
	i32 u0xc6ad4cd4,
	i32 u0xc8f9f1ee,
	i32 u0xc9018e26,
	i32 u0xcad733fe,
	i32 u0xcd48558b,
	i32 u0xcdcd4b9b,
	i32 u0xce9b9500,
	i32 u0xd0335bb3,
	i32 u0xd3617f4b,
	i32 u0xd3efad7f,
	i32 u0xd41d01f8,
	i32 u0xd49b9edc,
	i32 u0xd5172b76,
	i32 u0xd8fb6eb6,
	i32 u0xd9f3f0ed,
	i32 u0xda0f898e,
	i32 u0xda328ce7,
	i32 u0xda591c48,
	i32 u0xdb6088fa,
	i32 u0xdcba423b,
	i32 u0xddd316f1,
	i32 u0xde37835b,
	i32 u0xdf02126a,
	i32 u0xe2576d5f,
	i32 u0xe53e6412,
	i32 u0xe61dce18,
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
	i32 u0xf48fde0d,
	i32 u0xf4c4f654,
	i32 u0xf743864a,
	i32 u0xf7ef9414,
	i32 u0xf8c5cf12,
	i32 u0xfb5b0986,
	i32 u0xfcf1080f,
	i32 u0xfd61fd80,
	i32 u0xfdbfa0a2,
	i32 u0xfded7823,
	i32 u0xfe135861,
	i32 u0xfe5a18b1,
	i32 u0xff848ff0
], align 4

@modules_map_data = dso_local local_unnamed_addr constant [225 x %struct.TypeMapModuleEntry] [
			%struct.TypeMapModuleEntry {
		i32 u0x02e312e8, 
		i32 6612, 
		i32 31, 
		i32 143
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1c60d65b, 
		i32 6583, 
		i32 28, 
		i32 138
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2c1ea514, 
		i32 6331, 
		i32 24, 
		i32 4
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3ddfe9d6, 
		i32 6525, 
		i32 28, 
		i32 110
	},
	%struct.TypeMapModuleEntry {
		i32 u0x70a34fe7, 
		i32 6497, 
		i32 27, 
		i32 117
	},
	%struct.TypeMapModuleEntry {
		i32 u0x802a2de6, 
		i32 6644, 
		i32 24, 
		i32 141
	},
	%struct.TypeMapModuleEntry {
		i32 u0x95908164, 
		i32 6414, 
		i32 26, 
		i32 212
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa774c0fd, 
		i32 6890, 
		i32 26, 
		i32 196
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaae8e051, 
		i32 6917, 
		i32 23, 
		i32 101
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaba985a2, 
		i32 6386, 
		i32 27, 
		i32 104
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1799a11, 
		i32 6554, 
		i32 28, 
		i32 87
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe1c9dfd3, 
		i32 6356, 
		i32 29, 
		i32 124
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf4c2835d, 
		i32 6469, 
		i32 27, 
		i32 13
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf8ccd062, 
		i32 6441, 
		i32 27, 
		i32 204
	},

			%struct.TypeMapModuleEntry {
		i32 u0x0090c23b, 
		i32 287, 
		i32 47, 
		i32 222
	},
	%struct.TypeMapModuleEntry {
		i32 u0x03e3db67, 
		i32 4399, 
		i32 40, 
		i32 90
	},
	%struct.TypeMapModuleEntry {
		i32 u0x05b39e22, 
		i32 1127, 
		i32 21, 
		i32 102
	},
	%struct.TypeMapModuleEntry {
		i32 u0x05e6cf7f, 
		i32 4083, 
		i32 40, 
		i32 19
	},
	%struct.TypeMapModuleEntry {
		i32 u0x06f3fbc1, 
		i32 759, 
		i32 25, 
		i32 161
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0a3c7345, 
		i32 1291, 
		i32 16, 
		i32 213
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0ad80ecb, 
		i32 1433, 
		i32 45, 
		i32 220
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0bb7709a, 
		i32 1699, 
		i32 42, 
		i32 56
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0e94b9ba, 
		i32 3585, 
		i32 26, 
		i32 68
	},
	%struct.TypeMapModuleEntry {
		i32 u0x122ba793, 
		i32 1414, 
		i32 18, 
		i32 120
	},
	%struct.TypeMapModuleEntry {
		i32 u0x12312abc, 
		i32 5397, 
		i32 14, 
		i32 118
	},
	%struct.TypeMapModuleEntry {
		i32 u0x16327e29, 
		i32 4542, 
		i32 32, 
		i32 44
	},
	%struct.TypeMapModuleEntry {
		i32 u0x172c2d9e, 
		i32 4333, 
		i32 30, 
		i32 79
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1787d288, 
		i32 5608, 
		i32 26, 
		i32 137
	},
	%struct.TypeMapModuleEntry {
		i32 u0x17bf9ea8, 
		i32 3285, 
		i32 47, 
		i32 84
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1833c2ab, 
		i32 3855, 
		i32 23, 
		i32 132
	},
	%struct.TypeMapModuleEntry {
		i32 u0x185e43d7, 
		i32 2031, 
		i32 34, 
		i32 203
	},
	%struct.TypeMapModuleEntry {
		i32 u0x210f333d, 
		i32 0, 
		i32 39, 
		i32 80
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2146e763, 
		i32 4674, 
		i32 34, 
		i32 106
	},
	%struct.TypeMapModuleEntry {
		i32 u0x23271c3f, 
		i32 2642, 
		i32 53, 
		i32 73
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2583e456, 
		i32 808, 
		i32 47, 
		i32 193
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2af7058b, 
		i32 5379, 
		i32 17, 
		i32 5
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2c8f8179, 
		i32 3934, 
		i32 29, 
		i32 148
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2ca97ddf, 
		i32 4021, 
		i32 25, 
		i32 64
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2d201929, 
		i32 3988, 
		i32 32, 
		i32 46
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2d4ea97a, 
		i32 3739, 
		i32 19, 
		i32 187
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2edec60d, 
		i32 3243, 
		i32 41, 
		i32 166
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2f009280, 
		i32 1592, 
		i32 47, 
		i32 179
	},
	%struct.TypeMapModuleEntry {
		i32 u0x30ed9f1e, 
		i32 5177, 
		i32 12, 
		i32 10
	},
	%struct.TypeMapModuleEntry {
		i32 u0x30f61ba2, 
		i32 5854, 
		i32 21, 
		i32 78
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3154426a, 
		i32 4814, 
		i32 31, 
		i32 30
	},
	%struct.TypeMapModuleEntry {
		i32 u0x32e8e473, 
		i32 5801, 
		i32 21, 
		i32 157
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3313e4b9, 
		i32 4440, 
		i32 66, 
		i32 1
	},
	%struct.TypeMapModuleEntry {
		i32 u0x358ffe39, 
		i32 5838, 
		i32 15, 
		i32 214
	},
	%struct.TypeMapModuleEntry {
		i32 u0x36edca22, 
		i32 5742, 
		i32 29, 
		i32 191
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3a1e2841, 
		i32 3149, 
		i32 34, 
		i32 122
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3cb8c935, 
		i32 3498, 
		i32 30, 
		i32 59
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3d69258c, 
		i32 856, 
		i32 58, 
		i32 174
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3f721fca, 
		i32 4124, 
		i32 43, 
		i32 21
	},
	%struct.TypeMapModuleEntry {
		i32 u0x400c89c4, 
		i32 1006, 
		i32 22, 
		i32 200
	},
	%struct.TypeMapModuleEntry {
		i32 u0x40103ac2, 
		i32 1198, 
		i32 33, 
		i32 93
	},
	%struct.TypeMapModuleEntry {
		i32 u0x40118985, 
		i32 2516, 
		i32 35, 
		i32 35
	},
	%struct.TypeMapModuleEntry {
		i32 u0x412c01e7, 
		i32 1351, 
		i32 29, 
		i32 186
	},
	%struct.TypeMapModuleEntry {
		i32 u0x43cbbf2c, 
		i32 5982, 
		i32 35, 
		i32 180
	},
	%struct.TypeMapModuleEntry {
		i32 u0x457a5432, 
		i32 1273, 
		i32 17, 
		i32 74
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4727345b, 
		i32 520, 
		i32 26, 
		i32 184
	},
	%struct.TypeMapModuleEntry {
		i32 u0x481b3a2b, 
		i32 2066, 
		i32 43, 
		i32 209
	},
	%struct.TypeMapModuleEntry {
		i32 u0x494fd763, 
		i32 5668, 
		i32 16, 
		i32 194
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4a09af62, 
		i32 4709, 
		i32 34, 
		i32 199
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4a4f5a6a, 
		i32 100, 
		i32 26, 
		i32 181
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4bc3efc0, 
		i32 73, 
		i32 26, 
		i32 182
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4c39b64a, 
		i32 3879, 
		i32 22, 
		i32 100
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4c835260, 
		i32 970, 
		i32 35, 
		i32 150
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4d44182e, 
		i32 4168, 
		i32 55, 
		i32 153
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4f139185, 
		i32 5277, 
		i32 20, 
		i32 81
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4f45321f, 
		i32 6161, 
		i32 38, 
		i32 177
	},
	%struct.TypeMapModuleEntry {
		i32 u0x511c1318, 
		i32 4047, 
		i32 35, 
		i32 54
	},
	%struct.TypeMapModuleEntry {
		i32 u0x53a3ac2b, 
		i32 1501, 
		i32 17, 
		i32 67
	},
	%struct.TypeMapModuleEntry {
		i32 u0x57cc8b83, 
		i32 1029, 
		i32 22, 
		i32 218
	},
	%struct.TypeMapModuleEntry {
		i32 u0x57cf6c2c, 
		i32 2231, 
		i32 26, 
		i32 58
	},
	%struct.TypeMapModuleEntry {
		i32 u0x58798862, 
		i32 732, 
		i32 26, 
		i32 170
	},
	%struct.TypeMapModuleEntry {
		i32 u0x59fe8a86, 
		i32 1308, 
		i32 24, 
		i32 215
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5becbcbf, 
		i32 5722, 
		i32 19, 
		i32 196
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5c4ff70f, 
		i32 4303, 
		i32 29, 
		i32 131
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5d73c9a5, 
		i32 587, 
		i32 23, 
		i32 162
	},
	%struct.TypeMapModuleEntry {
		i32 u0x643f186f, 
		i32 2151, 
		i32 35, 
		i32 75
	},
	%struct.TypeMapModuleEntry {
		i32 u0x645065c2, 
		i32 611, 
		i32 27, 
		i32 15
	},
	%struct.TypeMapModuleEntry {
		i32 u0x64c9854a, 
		i32 3560, 
		i32 24, 
		i32 149
	},
	%struct.TypeMapModuleEntry {
		i32 u0x65374da9, 
		i32 4886, 
		i32 32, 
		i32 50
	},
	%struct.TypeMapModuleEntry {
		i32 u0x67bcbbbd, 
		i32 6113, 
		i32 30, 
		i32 66
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6988dad3, 
		i32 1149, 
		i32 25, 
		i32 208
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6d425aa8, 
		i32 2599, 
		i32 42, 
		i32 97
	},
	%struct.TypeMapModuleEntry {
		i32 u0x70d6a19e, 
		i32 2898, 
		i32 37, 
		i32 188
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71654ef4, 
		i32 6018, 
		i32 19, 
		i32 48
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71e6fd1b, 
		i32 4644, 
		i32 29, 
		i32 197
	},
	%struct.TypeMapModuleEntry {
		i32 u0x721724ad, 
		i32 6250, 
		i32 39, 
		i32 156
	},
	%struct.TypeMapModuleEntry {
		i32 u0x72879948, 
		i32 5911, 
		i32 31, 
		i32 107
	},
	%struct.TypeMapModuleEntry {
		i32 u0x737a40c7, 
		i32 5772, 
		i32 28, 
		i32 11
	},
	%struct.TypeMapModuleEntry {
		i32 u0x74c3dc6d, 
		i32 5448, 
		i32 32, 
		i32 85
	},
	%struct.TypeMapModuleEntry {
		i32 u0x75204ff4, 
		i32 5412, 
		i32 19, 
		i32 171
	},
	%struct.TypeMapModuleEntry {
		i32 u0x76c7d716, 
		i32 2413, 
		i32 35, 
		i32 202
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7732d02a, 
		i32 4955, 
		i32 30, 
		i32 142
	},
	%struct.TypeMapModuleEntry {
		i32 u0x785a8d50, 
		i32 2719, 
		i32 20, 
		i32 192
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7ae0f373, 
		i32 4744, 
		i32 20, 
		i32 159
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7aeea472, 
		i32 2290, 
		i32 55, 
		i32 147
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c54d6ad, 
		i32 466, 
		i32 29, 
		i32 125
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c7d5c4f, 
		i32 3035, 
		i32 36, 
		i32 98
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7e8df79b, 
		i32 1929, 
		i32 37, 
		i32 2
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7e962720, 
		i32 2468, 
		i32 47, 
		i32 111
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7f19e6f4, 
		i32 5237, 
		i32 19, 
		i32 0
	},
	%struct.TypeMapModuleEntry {
		i32 u0x814f1e83, 
		i32 5823, 
		i32 14, 
		i32 17
	},
	%struct.TypeMapModuleEntry {
		i32 u0x81acec89, 
		i32 2187, 
		i32 43, 
		i32 22
	},
	%struct.TypeMapModuleEntry {
		i32 u0x81f97ddf, 
		i32 3011, 
		i32 23, 
		i32 45
	},
	%struct.TypeMapModuleEntry {
		i32 u0x85195bd7, 
		i32 5432, 
		i32 15, 
		i32 60
	},
	%struct.TypeMapModuleEntry {
		i32 u0x852d5f9b, 
		i32 3211, 
		i32 31, 
		i32 126
	},
	%struct.TypeMapModuleEntry {
		i32 u0x86f6c597, 
		i32 3902, 
		i32 31, 
		i32 164
	},
	%struct.TypeMapModuleEntry {
		i32 u0x876d6d4c, 
		i32 3333, 
		i32 38, 
		i32 140
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87a2c8e3, 
		i32 1537, 
		i32 28, 
		i32 219
	},
	%struct.TypeMapModuleEntry {
		i32 u0x88ecc4a9, 
		i32 3647, 
		i32 23, 
		i32 36
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8a7fc8f7, 
		i32 785, 
		i32 22, 
		i32 163
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8af6fe12, 
		i32 4765, 
		i32 23, 
		i32 41
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8e0424ea, 
		i32 5257, 
		i32 19, 
		i32 211
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8ea3b5b6, 
		i32 1103, 
		i32 23, 
		i32 169
	},
	%struct.TypeMapModuleEntry {
		i32 u0x902d4477, 
		i32 2258, 
		i32 31, 
		i32 112
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9128b9ab, 
		i32 3372, 
		i32 43, 
		i32 173
	},
	%struct.TypeMapModuleEntry {
		i32 u0x929e8ac8, 
		i32 1566, 
		i32 25, 
		i32 96
	},
	%struct.TypeMapModuleEntry {
		i32 u0x93537357, 
		i32 3612, 
		i32 34, 
		i32 207
	},
	%struct.TypeMapModuleEntry {
		i32 u0x936dd9cd, 
		i32 6228, 
		i32 21, 
		i32 8
	},
	%struct.TypeMapModuleEntry {
		i32 u0x942f4831, 
		i32 1995, 
		i32 35, 
		i32 94
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94b84716, 
		i32 2740, 
		i32 33, 
		i32 47
	},
	%struct.TypeMapModuleEntry {
		i32 u0x96fca08a, 
		i32 2449, 
		i32 18, 
		i32 135
	},
	%struct.TypeMapModuleEntry {
		i32 u0x982452e2, 
		i32 1175, 
		i32 22, 
		i32 115
	},
	%struct.TypeMapModuleEntry {
		i32 u0x999371ad, 
		i32 5498, 
		i32 19, 
		i32 27
	},
	%struct.TypeMapModuleEntry {
		i32 u0x99ec23f4, 
		i32 547, 
		i32 39, 
		i32 113
	},
	%struct.TypeMapModuleEntry {
		i32 u0x99fafaa0, 
		i32 394, 
		i32 25, 
		i32 32
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ace61cf, 
		i32 442, 
		i32 23, 
		i32 151
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ae32795, 
		i32 3671, 
		i32 35, 
		i32 105
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa02b4d53, 
		i32 3416, 
		i32 46, 
		i32 29
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa0a05887, 
		i32 4789, 
		i32 24, 
		i32 12
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa1f71cdd, 
		i32 5518, 
		i32 15, 
		i32 88
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa288690f, 
		i32 5481, 
		i32 16, 
		i32 7
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa3c45b72, 
		i32 5076, 
		i32 19, 
		i32 70
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa41f59b0, 
		i32 5050, 
		i32 25, 
		i32 61
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa42d22f6, 
		i32 4280, 
		i32 22, 
		i32 221
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa4e7d0ad, 
		i32 3072, 
		i32 42, 
		i32 185
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa52fc5d6, 
		i32 127, 
		i32 47, 
		i32 160
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa5a11bec, 
		i32 3791, 
		i32 15, 
		i32 130
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa5b9c450, 
		i32 4986, 
		i32 31, 
		i32 55
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa7541f99, 
		i32 4224, 
		i32 31, 
		i32 72
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa77cf9fa, 
		i32 496, 
		i32 23, 
		i32 127
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa8fa6cea, 
		i32 3463, 
		i32 34, 
		i32 6
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa9520bd4, 
		i32 6290, 
		i32 40, 
		i32 95
	},
	%struct.TypeMapModuleEntry {
		i32 u0xadf2a923, 
		i32 2110, 
		i32 40, 
		i32 71
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb05e0263, 
		i32 3831, 
		i32 23, 
		i32 38
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb1a151d2, 
		i32 5126, 
		i32 50, 
		i32 134
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb1f4031c, 
		i32 3184, 
		i32 26, 
		i32 128
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb27b103f, 
		i32 1333, 
		i32 17, 
		i32 158
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb28a49ba, 
		i32 3759, 
		i32 31, 
		i32 69
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb2ab0590, 
		i32 1052, 
		i32 25, 
		i32 39
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb40369bf, 
		i32 4919, 
		i32 35, 
		i32 109
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb46619ba, 
		i32 5576, 
		i32 14, 
		i32 31
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb4bc59e0, 
		i32 2346, 
		i32 66, 
		i32 189
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb56e9f10, 
		i32 6059, 
		i32 22, 
		i32 24
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb60240c5, 
		i32 1078, 
		i32 24, 
		i32 129
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb7beaa8d, 
		i32 1842, 
		i32 56, 
		i32 91
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbbbc8cdf, 
		i32 175, 
		i32 58, 
		i32 178
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbbd1e2b5, 
		i32 4610, 
		i32 33, 
		i32 183
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbca69053, 
		i32 6200, 
		i32 27, 
		i32 216
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbce61e8c, 
		i32 263, 
		i32 23, 
		i32 119
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbecba261, 
		i32 639, 
		i32 27, 
		i32 136
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbedfaea5, 
		i32 708, 
		i32 23, 
		i32 116
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbf345395, 
		i32 5298, 
		i32 19, 
		i32 176
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc024b34d, 
		i32 3707, 
		i32 31, 
		i32 23
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc05f9ccb, 
		i32 6082, 
		i32 30, 
		i32 198
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc0b19fa2, 
		i32 335, 
		i32 58, 
		i32 62
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc14cdca5, 
		i32 1381, 
		i32 32, 
		i32 92
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc18b19bd, 
		i32 5213, 
		i32 23, 
		i32 172
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc1bb5212, 
		i32 1742, 
		i32 53, 
		i32 43
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc2565031, 
		i32 234, 
		i32 28, 
		i32 201
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc4b24238, 
		i32 5534, 
		i32 23, 
		i32 217
	},
	%struct.TypeMapModuleEntry {
		i32 u0xcd089b3f, 
		i32 6038, 
		i32 20, 
		i32 18
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd032dc84, 
		i32 5190, 
		i32 22, 
		i32 42
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd0c2300c, 
		i32 5591, 
		i32 16, 
		i32 101
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1937f7f, 
		i32 5685, 
		i32 36, 
		i32 77
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1be8352, 
		i32 5096, 
		i32 29, 
		i32 52
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd5ee5cbf, 
		i32 5318, 
		i32 29, 
		i32 123
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdab5df9b, 
		i32 5943, 
		i32 38, 
		i32 57
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdb01576b, 
		i32 943, 
		i32 26, 
		i32 20
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdc29b37c, 
		i32 4256, 
		i32 23, 
		i32 40
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdc29eb36, 
		i32 4846, 
		i32 39, 
		i32 167
	},
	%struct.TypeMapModuleEntry {
		i32 u0xde787564, 
		i32 1899, 
		i32 29, 
		i32 28
	},
	%struct.TypeMapModuleEntry {
		i32 u0xde9b7fa2, 
		i32 1519, 
		i32 17, 
		i32 168
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdf554921, 
		i32 3529, 
		i32 30, 
		i32 76
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe28c0bec, 
		i32 915, 
		i32 27, 
		i32 145
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe63ce13c, 
		i32 2799, 
		i32 46, 
		i32 37
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe65e1932, 
		i32 667, 
		i32 40, 
		i32 14
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe6d12949, 
		i32 5651, 
		i32 16, 
		i32 65
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe6eab673, 
		i32 1232, 
		i32 18, 
		i32 99
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe77ad2ea, 
		i32 5635, 
		i32 15, 
		i32 33
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe7e37d0a, 
		i32 4507, 
		i32 34, 
		i32 25
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe8f31a81, 
		i32 3115, 
		i32 33, 
		i32 51
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe9000e2b, 
		i32 1967, 
		i32 27, 
		i32 114
	},
	%struct.TypeMapModuleEntry {
		i32 u0xea32f053, 
		i32 3964, 
		i32 23, 
		i32 83
	},
	%struct.TypeMapModuleEntry {
		i32 u0xea4f6c83, 
		i32 5876, 
		i32 34, 
		i32 206
	},
	%struct.TypeMapModuleEntry {
		i32 u0xec4279b7, 
		i32 40, 
		i32 32, 
		i32 26
	},
	%struct.TypeMapModuleEntry {
		i32 u0xecb1af7e, 
		i32 4364, 
		i32 34, 
		i32 34
	},
	%struct.TypeMapModuleEntry {
		i32 u0xeeff84b4, 
		i32 6144, 
		i32 16, 
		i32 53
	},
	%struct.TypeMapModuleEntry {
		i32 u0xefccd2e9, 
		i32 1640, 
		i32 58, 
		i32 108
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf0c8a638, 
		i32 1796, 
		i32 45, 
		i32 210
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf19a7b41, 
		i32 1251, 
		i32 21, 
		i32 121
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf24bbe3a, 
		i32 420, 
		i32 21, 
		i32 205
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf3a5e091, 
		i32 2552, 
		i32 46, 
		i32 139
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf61e6075, 
		i32 2774, 
		i32 24, 
		i32 146
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf8082eec, 
		i32 2696, 
		i32 22, 
		i32 165
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf88d3f38, 
		i32 2846, 
		i32 51, 
		i32 9
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfa2a0cd8, 
		i32 1479, 
		i32 21, 
		i32 133
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfa7d26e8, 
		i32 5558, 
		i32 17, 
		i32 190
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfbfb7fd1, 
		i32 2936, 
		i32 74, 
		i32 144
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfd3563e7, 
		i32 4575, 
		i32 34, 
		i32 82
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfd646fae, 
		i32 5018, 
		i32 31, 
		i32 16
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfdac30d7, 
		i32 3807, 
		i32 23, 
		i32 103
	},
	%struct.TypeMapModuleEntry {
		i32 u0xffa166c9, 
		i32 5348, 
		i32 30, 
		i32 86
	},

			%struct.TypeMapModuleEntry {
		i32 u0x13d47a47, 
		i32 6812, 
		i32 22, 
		i32 152
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4621a70a, 
		i32 6720, 
		i32 21, 
		i32 89
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5bb01145, 
		i32 6835, 
		i32 29, 
		i32 63
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5f506d9f, 
		i32 6742, 
		i32 22, 
		i32 195
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9017a6b7, 
		i32 6865, 
		i32 24, 
		i32 154
	},
	%struct.TypeMapModuleEntry {
		i32 u0x91171c40, 
		i32 6693, 
		i32 26, 
		i32 175
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd7251ba3, 
		i32 6765, 
		i32 28, 
		i32 49
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd8a5bc54, 
		i32 6669, 
		i32 23, 
		i32 155
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe7e6fb39, 
		i32 6794, 
		i32 17, 
		i32 3
	}
], align 4

@modules_duplicates_data = dso_local local_unnamed_addr constant [74 x %struct.TypeMapModuleEntry] [
			%struct.TypeMapModuleEntry {
		i32 u0x21239c95, 
		i32 6941, 
		i32 33, 
		i32 4
	},
	%struct.TypeMapModuleEntry {
		i32 u0xffe59a0c, 
		i32 6975, 
		i32 30, 
		i32 4
	},

			%struct.TypeMapModuleEntry {
		i32 u0x049194c8, 
		i32 7923, 
		i32 28, 
		i32 133
	},
	%struct.TypeMapModuleEntry {
		i32 u0x06396723, 
		i32 7462, 
		i32 34, 
		i32 15
	},
	%struct.TypeMapModuleEntry {
		i32 u0x07afb5b4, 
		i32 9706, 
		i32 28, 
		i32 78
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1336b9dd, 
		i32 9035, 
		i32 22, 
		i32 130
	},
	%struct.TypeMapModuleEntry {
		i32 u0x19a65b16, 
		i32 8752, 
		i32 40, 
		i32 51
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1d96bb5f, 
		i32 9338, 
		i32 37, 
		i32 142
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1fed1401, 
		i32 7897, 
		i32 25, 
		i32 120
	},
	%struct.TypeMapModuleEntry {
		i32 u0x240a140d, 
		i32 9793, 
		i32 23, 
		i32 53
	},
	%struct.TypeMapModuleEntry {
		i32 u0x250c970c, 
		i32 7299, 
		i32 33, 
		i32 181
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2db42622, 
		i32 7431, 
		i32 30, 
		i32 162
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3573fd78, 
		i32 8916, 
		i32 32, 
		i32 59
	},
	%struct.TypeMapModuleEntry {
		i32 u0x39f4e2d2, 
		i32 7844, 
		i32 52, 
		i32 220
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3e63fe42, 
		i32 7616, 
		i32 29, 
		i32 218
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3f10c419, 
		i32 7127, 
		i32 54, 
		i32 160
	},
	%struct.TypeMapModuleEntry {
		i32 u0x407aa31c, 
		i32 7093, 
		i32 33, 
		i32 182
	},
	%struct.TypeMapModuleEntry {
		i32 u0x43ac48b9, 
		i32 8449, 
		i32 31, 
		i32 146
	},
	%struct.TypeMapModuleEntry {
		i32 u0x50ba1123, 
		i32 7360, 
		i32 33, 
		i32 201
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5425d28a, 
		i32 7497, 
		i32 54, 
		i32 193
	},
	%struct.TypeMapModuleEntry {
		i32 u0x585136ec, 
		i32 7006, 
		i32 46, 
		i32 80
	},
	%struct.TypeMapModuleEntry {
		i32 u0x599b5dab, 
		i32 8821, 
		i32 48, 
		i32 166
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5a712091, 
		i32 7679, 
		i32 31, 
		i32 129
	},
	%struct.TypeMapModuleEntry {
		i32 u0x615608ea, 
		i32 7182, 
		i32 28, 
		i32 181
	},
	%struct.TypeMapModuleEntry {
		i32 u0x61f67d7d, 
		i32 9525, 
		i32 27, 
		i32 81
	},
	%struct.TypeMapModuleEntry {
		i32 u0x67e3bdbc, 
		i32 7771, 
		i32 32, 
		i32 208
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6cc60f9e, 
		i32 9132, 
		i32 41, 
		i32 34
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6f6c1b5a, 
		i32 8949, 
		i32 32, 
		i32 76
	},
	%struct.TypeMapModuleEntry {
		i32 u0x73235636, 
		i32 8721, 
		i32 30, 
		i32 45
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7433310d, 
		i32 9222, 
		i32 73, 
		i32 1
	},
	%struct.TypeMapModuleEntry {
		i32 u0x746322db, 
		i32 7333, 
		i32 26, 
		i32 201
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c2f0b9c, 
		i32 8110, 
		i32 50, 
		i32 209
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8064e9dc, 
		i32 8399, 
		i32 49, 
		i32 97
	},
	%struct.TypeMapModuleEntry {
		i32 u0x865c17ee, 
		i32 7646, 
		i32 32, 
		i32 39
	},
	%struct.TypeMapModuleEntry {
		i32 u0x86b155b5, 
		i32 9684, 
		i32 21, 
		i32 17
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87557b9b, 
		i32 9498, 
		i32 26, 
		i32 0
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87b4e344, 
		i32 7394, 
		i32 36, 
		i32 125
	},
	%struct.TypeMapModuleEntry {
		i32 u0x89e83db8, 
		i32 8676, 
		i32 44, 
		i32 188
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8e07682f, 
		i32 9058, 
		i32 42, 
		i32 54
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94a42e96, 
		i32 9403, 
		i32 36, 
		i32 52
	},
	%struct.TypeMapModuleEntry {
		i32 u0x950812b4, 
		i32 7211, 
		i32 54, 
		i32 222
	},
	%struct.TypeMapModuleEntry {
		i32 u0x96220587, 
		i32 7742, 
		i32 28, 
		i32 102
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9636f087, 
		i32 9009, 
		i32 25, 
		i32 36
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9781961f, 
		i32 8258, 
		i32 42, 
		i32 202
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ad28e10, 
		i32 9440, 
		i32 57, 
		i32 134
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9b06f7e1, 
		i32 9655, 
		i32 28, 
		i32 157
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9dbf5e3f, 
		i32 9617, 
		i32 37, 
		i32 86
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9e104827, 
		i32 9101, 
		i32 30, 
		i32 40
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa2ca1f27, 
		i32 9580, 
		i32 36, 
		i32 123
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaa48c441, 
		i32 7804, 
		i32 39, 
		i32 92
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaccb9495, 
		i32 8481, 
		i32 53, 
		i32 37
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaee792e5, 
		i32 9766, 
		i32 26, 
		i32 48
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaf38e600, 
		i32 8870, 
		i32 45, 
		i32 140
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaf8fbbbf, 
		i32 9553, 
		i32 26, 
		i32 176
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb137896d, 
		i32 8301, 
		i32 54, 
		i32 111
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb8367e70, 
		i32 8594, 
		i32 81, 
		i32 144
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb8bbd734, 
		i32 7266, 
		i32 32, 
		i32 32
	},
	%struct.TypeMapModuleEntry {
		i32 u0xba7604e5, 
		i32 7711, 
		i32 30, 
		i32 169
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbec55d28, 
		i32 9296, 
		i32 41, 
		i32 25
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc2fc5491, 
		i32 9174, 
		i32 47, 
		i32 90
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc3610c2f, 
		i32 8224, 
		i32 33, 
		i32 58
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc3e1ba80, 
		i32 9735, 
		i32 30, 
		i32 217
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc5d620e2, 
		i32 8356, 
		i32 42, 
		i32 35
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd406695f, 
		i32 8793, 
		i32 27, 
		i32 192
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd5af311e, 
		i32 8007, 
		i32 49, 
		i32 56
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd6dc9343, 
		i32 7586, 
		i32 29, 
		i32 200
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd7201931, 
		i32 9376, 
		i32 26, 
		i32 70
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd856d00f, 
		i32 8161, 
		i32 62, 
		i32 147
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdddaef8f, 
		i32 7552, 
		i32 33, 
		i32 20
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe2becd8b, 
		i32 8982, 
		i32 26, 
		i32 149
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe35e1fc9, 
		i32 8057, 
		i32 52, 
		i32 210
	},
	%struct.TypeMapModuleEntry {
		i32 u0xedd1ccd1, 
		i32 8535, 
		i32 58, 
		i32 9
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfe5258f4, 
		i32 7952, 
		i32 54, 
		i32 179
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfeb00079, 
		i32 7053, 
		i32 39, 
		i32 26
	}
], align 4

@java_to_managed_map = dso_local local_unnamed_addr constant [223 x %struct.TypeMapJava] [
	%struct.TypeMapJava {
		i32 1, 
		i32 5237, 
		i32 19, 
		i32 u0x020001cf, 
		i32 5191, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4440, 
		i32 66, 
		i32 u0x020001a2, 
		i32 4395, 
		i32 66
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1929, 
		i32 37, 
		i32 u0x020000f2, 
		i32 1939, 
		i32 37
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6794, 
		i32 17, 
		i32 u0x0200000a, 
		i32 6611, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6331, 
		i32 24, 
		i32 u0x02000003, 
		i32 6256, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5379, 
		i32 17, 
		i32 u0x020001da, 
		i32 5329, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3463, 
		i32 34, 
		i32 u0x02000154, 
		i32 3443, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5481, 
		i32 16, 
		i32 u0x020001df, 
		i32 5431, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6228, 
		i32 21, 
		i32 u0x02000206, 
		i32 6169, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2846, 
		i32 51, 
		i32 u0x02000125, 
		i32 2851, 
		i32 49
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5177, 
		i32 12, 
		i32 u0x020001cc, 
		i32 5131, 
		i32 12
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5772, 
		i32 28, 
		i32 u0x020001ee, 
		i32 5719, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4789, 
		i32 24, 
		i32 u0x020001b3, 
		i32 4743, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6469, 
		i32 27, 
		i32 u0x0200003c, 
		i32 6288, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 667, 
		i32 40, 
		i32 u0x0200009e, 
		i32 668, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 611, 
		i32 27, 
		i32 u0x0200009b, 
		i32 613, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5018, 
		i32 31, 
		i32 u0x020001be, 
		i32 4972, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5823, 
		i32 14, 
		i32 u0x020001f1, 
		i32 5770, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6038, 
		i32 20, 
		i32 u0x020001fe, 
		i32 5983, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4083, 
		i32 40, 
		i32 u0x02000191, 
		i32 4043, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 943, 
		i32 26, 
		i32 u0x020000b0, 
		i32 947, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4124, 
		i32 43, 
		i32 u0x02000193, 
		i32 4083, 
		i32 42
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2187, 
		i32 43, 
		i32 u0x020000fe, 
		i32 2197, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3707, 
		i32 31, 
		i32 u0x0200017d, 
		i32 3668, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6059, 
		i32 22, 
		i32 u0x020001ff, 
		i32 6000, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4507, 
		i32 34, 
		i32 u0x020001a4, 
		i32 4462, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 40, 
		i32 32, 
		i32 u0x02000077, 
		i32 39, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5498, 
		i32 19, 
		i32 u0x020001e0, 
		i32 5448, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1899, 
		i32 29, 
		i32 u0x020000f1, 
		i32 1909, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3416, 
		i32 46, 
		i32 u0x02000141, 
		i32 3398, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4814, 
		i32 31, 
		i32 u0x020001b4, 
		i32 4768, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5576, 
		i32 14, 
		i32 u0x020001e4, 
		i32 5525, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 394, 
		i32 25, 
		i32 u0x0200008d, 
		i32 397, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5635, 
		i32 15, 
		i32 u0x020001e7, 
		i32 5584, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4364, 
		i32 34, 
		i32 u0x0200019e, 
		i32 4320, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2516, 
		i32 35, 
		i32 u0x02000110, 
		i32 2525, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3647, 
		i32 23, 
		i32 u0x02000166, 
		i32 3609, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2799, 
		i32 46, 
		i32 u0x02000123, 
		i32 2806, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3831, 
		i32 23, 
		i32 u0x02000184, 
		i32 3792, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1052, 
		i32 25, 
		i32 u0x020000bb, 
		i32 1058, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4256, 
		i32 23, 
		i32 u0x02000196, 
		i32 4212, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4765, 
		i32 23, 
		i32 u0x020001b2, 
		i32 4719, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5190, 
		i32 22, 
		i32 u0x020001cd, 
		i32 5144, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1742, 
		i32 53, 
		i32 u0x020000e6, 
		i32 1745, 
		i32 57
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4542, 
		i32 32, 
		i32 u0x020001a6, 
		i32 4496, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3011, 
		i32 23, 
		i32 u0x02000130, 
		i32 3009, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3988, 
		i32 32, 
		i32 u0x0200018d, 
		i32 3949, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2740, 
		i32 33, 
		i32 u0x0200011e, 
		i32 2749, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6018, 
		i32 19, 
		i32 u0x020001fc, 
		i32 5964, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6765, 
		i32 28, 
		i32 u0x02000009, 
		i32 6565, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4886, 
		i32 32, 
		i32 u0x020001b6, 
		i32 4840, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3115, 
		i32 33, 
		i32 u0x02000134, 
		i32 3110, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5096, 
		i32 29, 
		i32 u0x020001c8, 
		i32 5050, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6144, 
		i32 16, 
		i32 u0x02000202, 
		i32 6085, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4047, 
		i32 35, 
		i32 u0x02000190, 
		i32 4008, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4986, 
		i32 31, 
		i32 u0x020001ba, 
		i32 4940, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1699, 
		i32 42, 
		i32 u0x020000e3, 
		i32 1703, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5943, 
		i32 38, 
		i32 u0x020001fa, 
		i32 5889, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2231, 
		i32 26, 
		i32 u0x02000100, 
		i32 2241, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3498, 
		i32 30, 
		i32 u0x02000157, 
		i32 3483, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5432, 
		i32 15, 
		i32 u0x020001dd, 
		i32 5382, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5050, 
		i32 25, 
		i32 u0x020001c1, 
		i32 5004, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 335, 
		i32 58, 
		i32 u0x02000089, 
		i32 334, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6835, 
		i32 29, 
		i32 u0x02000013, 
		i32 6686, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4021, 
		i32 25, 
		i32 u0x0200018e, 
		i32 3982, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5651, 
		i32 16, 
		i32 u0x020001e8, 
		i32 5600, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6113, 
		i32 30, 
		i32 u0x02000201, 
		i32 6054, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1501, 
		i32 17, 
		i32 u0x020000da, 
		i32 1502, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3585, 
		i32 26, 
		i32 u0x02000164, 
		i32 3542, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3759, 
		i32 31, 
		i32 u0x0200017f, 
		i32 3720, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5076, 
		i32 19, 
		i32 u0x020001c3, 
		i32 5030, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2110, 
		i32 40, 
		i32 u0x020000fb, 
		i32 2120, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4224, 
		i32 31, 
		i32 u0x02000195, 
		i32 4181, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2642, 
		i32 53, 
		i32 u0x02000116, 
		i32 2650, 
		i32 56
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1273, 
		i32 17, 
		i32 u0x020000cc, 
		i32 1274, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2151, 
		i32 35, 
		i32 u0x020000fd, 
		i32 2161, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3529, 
		i32 30, 
		i32 u0x02000159, 
		i32 3504, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5685, 
		i32 36, 
		i32 u0x020001eb, 
		i32 5634, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5854, 
		i32 21, 
		i32 u0x020001f4, 
		i32 5801, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4333, 
		i32 30, 
		i32 u0x0200019c, 
		i32 4289, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 0, 
		i32 39, 
		i32 u0x02000075, 
		i32 0, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5277, 
		i32 20, 
		i32 u0x020001d2, 
		i32 5231, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4575, 
		i32 34, 
		i32 u0x020001a7, 
		i32 4529, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3964, 
		i32 23, 
		i32 u0x0200018c, 
		i32 3925, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3285, 
		i32 47, 
		i32 u0x0200013d, 
		i32 3274, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5448, 
		i32 32, 
		i32 u0x020001de, 
		i32 5398, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5348, 
		i32 30, 
		i32 u0x020001d8, 
		i32 5299, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6554, 
		i32 28, 
		i32 u0x02000048, 
		i32 6297, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5518, 
		i32 15, 
		i32 u0x020001e1, 
		i32 5468, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6720, 
		i32 21, 
		i32 u0x02000007, 
		i32 6486, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4399, 
		i32 40, 
		i32 u0x020001a0, 
		i32 4354, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1842, 
		i32 56, 
		i32 u0x020000e9, 
		i32 1848, 
		i32 60
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1381, 
		i32 32, 
		i32 u0x020000d2, 
		i32 1382, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1198, 
		i32 33, 
		i32 u0x020000c9, 
		i32 1199, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1995, 
		i32 35, 
		i32 u0x020000f7, 
		i32 2005, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6290, 
		i32 40, 
		i32 u0x02000222, 
		i32 6231, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1566, 
		i32 25, 
		i32 u0x020000df, 
		i32 1567, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2599, 
		i32 42, 
		i32 u0x02000113, 
		i32 2609, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3035, 
		i32 36, 
		i32 u0x02000131, 
		i32 3032, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1232, 
		i32 18, 
		i32 u0x020000ca, 
		i32 1233, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3879, 
		i32 22, 
		i32 u0x02000188, 
		i32 3840, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5591, 
		i32 16, 
		i32 u0x020001e5, 
		i32 5540, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1127, 
		i32 21, 
		i32 u0x020000c2, 
		i32 1130, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3807, 
		i32 23, 
		i32 u0x02000183, 
		i32 3768, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6386, 
		i32 27, 
		i32 u0x02000030, 
		i32 6279, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3671, 
		i32 35, 
		i32 u0x02000172, 
		i32 3627, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4674, 
		i32 34, 
		i32 u0x020001aa, 
		i32 4628, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5911, 
		i32 31, 
		i32 u0x020001f9, 
		i32 5857, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1640, 
		i32 58, 
		i32 u0x020000e2, 
		i32 1640, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4919, 
		i32 35, 
		i32 u0x020001b7, 
		i32 4873, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6525, 
		i32 28, 
		i32 u0x02000044, 
		i32 6294, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2468, 
		i32 47, 
		i32 u0x0200010e, 
		i32 2479, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2258, 
		i32 31, 
		i32 u0x02000101, 
		i32 2268, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 547, 
		i32 39, 
		i32 u0x02000098, 
		i32 550, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1967, 
		i32 27, 
		i32 u0x020000f6, 
		i32 1977, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1175, 
		i32 22, 
		i32 u0x020000c8, 
		i32 1176, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 708, 
		i32 23, 
		i32 u0x0200009f, 
		i32 709, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6497, 
		i32 27, 
		i32 u0x02000040, 
		i32 6291, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5397, 
		i32 14, 
		i32 u0x020001db, 
		i32 5347, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 263, 
		i32 23, 
		i32 u0x02000085, 
		i32 263, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1414, 
		i32 18, 
		i32 u0x020000d4, 
		i32 1416, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1251, 
		i32 21, 
		i32 u0x020000cb, 
		i32 1252, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3149, 
		i32 34, 
		i32 u0x02000136, 
		i32 3143, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5318, 
		i32 29, 
		i32 u0x020001d6, 
		i32 5271, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6356, 
		i32 29, 
		i32 u0x0200002c, 
		i32 6276, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 466, 
		i32 29, 
		i32 u0x02000094, 
		i32 469, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3211, 
		i32 31, 
		i32 u0x0200013a, 
		i32 3203, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 496, 
		i32 23, 
		i32 u0x02000096, 
		i32 499, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3184, 
		i32 26, 
		i32 u0x02000139, 
		i32 3177, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1078, 
		i32 24, 
		i32 u0x020000bd, 
		i32 1083, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3791, 
		i32 15, 
		i32 u0x02000181, 
		i32 3752, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4303, 
		i32 29, 
		i32 u0x0200019a, 
		i32 4259, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3855, 
		i32 23, 
		i32 u0x02000187, 
		i32 3816, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1479, 
		i32 21, 
		i32 u0x020000d8, 
		i32 1480, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5126, 
		i32 50, 
		i32 u0x020001ca, 
		i32 5080, 
		i32 50
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2449, 
		i32 18, 
		i32 u0x0200010d, 
		i32 2461, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 639, 
		i32 27, 
		i32 u0x0200009d, 
		i32 640, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5608, 
		i32 26, 
		i32 u0x020001e6, 
		i32 5557, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6583, 
		i32 28, 
		i32 u0x0200004b, 
		i32 6300, 
		i32 36
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2552, 
		i32 46, 
		i32 u0x02000112, 
		i32 2559, 
		i32 49
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3333, 
		i32 38, 
		i32 u0x0200013e, 
		i32 3320, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6644, 
		i32 24, 
		i32 u0x02000095, 
		i32 6377, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4955, 
		i32 30, 
		i32 u0x020001b8, 
		i32 4909, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6612, 
		i32 31, 
		i32 u0x0200004c, 
		i32 6337, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2936, 
		i32 74, 
		i32 u0x02000128, 
		i32 2937, 
		i32 71
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 915, 
		i32 27, 
		i32 u0x020000af, 
		i32 919, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2774, 
		i32 24, 
		i32 u0x02000120, 
		i32 2782, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2290, 
		i32 55, 
		i32 u0x02000102, 
		i32 2300, 
		i32 54
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3934, 
		i32 29, 
		i32 u0x0200018b, 
		i32 3895, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3560, 
		i32 24, 
		i32 u0x02000162, 
		i32 3522, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 970, 
		i32 35, 
		i32 u0x020000b4, 
		i32 973, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 442, 
		i32 23, 
		i32 u0x02000093, 
		i32 445, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6812, 
		i32 22, 
		i32 u0x02000012, 
		i32 6646, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4168, 
		i32 55, 
		i32 u0x02000194, 
		i32 4126, 
		i32 54
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6865, 
		i32 24, 
		i32 u0x02000014, 
		i32 6733, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6669, 
		i32 23, 
		i32 u0x02000005, 
		i32 6401, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6250, 
		i32 39, 
		i32 u0x02000207, 
		i32 6191, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5801, 
		i32 21, 
		i32 u0x020001ef, 
		i32 5748, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1333, 
		i32 17, 
		i32 u0x020000d0, 
		i32 1334, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4744, 
		i32 20, 
		i32 u0x020001b1, 
		i32 4698, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 127, 
		i32 47, 
		i32 u0x0200007c, 
		i32 126, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 759, 
		i32 25, 
		i32 u0x020000a2, 
		i32 760, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 587, 
		i32 23, 
		i32 u0x02000099, 
		i32 590, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 785, 
		i32 22, 
		i32 u0x020000a3, 
		i32 786, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3902, 
		i32 31, 
		i32 u0x0200018a, 
		i32 3863, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2696, 
		i32 22, 
		i32 u0x0200011c, 
		i32 2707, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3243, 
		i32 41, 
		i32 u0x0200013b, 
		i32 3234, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4846, 
		i32 39, 
		i32 u0x020001b5, 
		i32 4800, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1519, 
		i32 17, 
		i32 u0x020000db, 
		i32 1520, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1103, 
		i32 23, 
		i32 u0x020000bf, 
		i32 1107, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 732, 
		i32 26, 
		i32 u0x020000a1, 
		i32 733, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5412, 
		i32 19, 
		i32 u0x020001dc, 
		i32 5362, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5213, 
		i32 23, 
		i32 u0x020001ce, 
		i32 5167, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3372, 
		i32 43, 
		i32 u0x02000140, 
		i32 3356, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 856, 
		i32 58, 
		i32 u0x020000a9, 
		i32 856, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6693, 
		i32 26, 
		i32 u0x02000006, 
		i32 6442, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5298, 
		i32 19, 
		i32 u0x020001d4, 
		i32 5252, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6161, 
		i32 38, 
		i32 u0x02000204, 
		i32 6102, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 175, 
		i32 58, 
		i32 u0x0200007f, 
		i32 173, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1592, 
		i32 47, 
		i32 u0x020000e0, 
		i32 1593, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5982, 
		i32 35, 
		i32 u0x020001fb, 
		i32 5928, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 100, 
		i32 26, 
		i32 u0x0200007b, 
		i32 99, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 73, 
		i32 26, 
		i32 u0x02000079, 
		i32 72, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4610, 
		i32 33, 
		i32 u0x020001a8, 
		i32 4564, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 520, 
		i32 26, 
		i32 u0x02000097, 
		i32 523, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3072, 
		i32 42, 
		i32 u0x02000132, 
		i32 3068, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1351, 
		i32 29, 
		i32 u0x020000d1, 
		i32 1352, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3739, 
		i32 19, 
		i32 u0x0200017e, 
		i32 3700, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2898, 
		i32 37, 
		i32 u0x02000127, 
		i32 2901, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2346, 
		i32 66, 
		i32 u0x02000105, 
		i32 2355, 
		i32 70
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5558, 
		i32 17, 
		i32 u0x020001e3, 
		i32 5507, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5742, 
		i32 29, 
		i32 u0x020001ed, 
		i32 5689, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2719, 
		i32 20, 
		i32 u0x0200011d, 
		i32 2729, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 808, 
		i32 47, 
		i32 u0x020000a4, 
		i32 809, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5668, 
		i32 16, 
		i32 u0x020001ea, 
		i32 5617, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 6742, 
		i32 22, 
		i32 u0x02000008, 
		i32 6525, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5722, 
		i32 19, 
		i32 u0x020001ec, 
		i32 5669, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4644, 
		i32 29, 
		i32 u0x020001a9, 
		i32 4598, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6082, 
		i32 30, 
		i32 u0x02000200, 
		i32 6023, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4709, 
		i32 34, 
		i32 u0x020001ad, 
		i32 4663, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1006, 
		i32 22, 
		i32 u0x020000b5, 
		i32 1014, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 234, 
		i32 28, 
		i32 u0x02000084, 
		i32 236, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2413, 
		i32 35, 
		i32 u0x0200010a, 
		i32 2426, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2031, 
		i32 34, 
		i32 u0x020000f8, 
		i32 2041, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6441, 
		i32 27, 
		i32 u0x02000038, 
		i32 6285, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 420, 
		i32 21, 
		i32 u0x02000092, 
		i32 423, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5876, 
		i32 34, 
		i32 u0x020001f8, 
		i32 5822, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 3612, 
		i32 34, 
		i32 u0x02000165, 
		i32 3574, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1149, 
		i32 25, 
		i32 u0x020000c5, 
		i32 1151, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 2066, 
		i32 43, 
		i32 u0x020000f9, 
		i32 2076, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1796, 
		i32 45, 
		i32 u0x020000e7, 
		i32 1803, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5257, 
		i32 19, 
		i32 u0x020001d1, 
		i32 5211, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 6414, 
		i32 26, 
		i32 u0x02000034, 
		i32 6282, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1291, 
		i32 16, 
		i32 u0x020000cd, 
		i32 1292, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5838, 
		i32 15, 
		i32 u0x020001f3, 
		i32 5785, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1308, 
		i32 24, 
		i32 u0x020000ce, 
		i32 1309, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 6200, 
		i32 27, 
		i32 u0x02000205, 
		i32 6141, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5534, 
		i32 23, 
		i32 u0x020001e2, 
		i32 5484, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1029, 
		i32 22, 
		i32 u0x020000b8, 
		i32 1036, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1537, 
		i32 28, 
		i32 u0x020000dc, 
		i32 1538, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 1433, 
		i32 45, 
		i32 u0x020000d5, 
		i32 1435, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 4280, 
		i32 22, 
		i32 u0x02000197, 
		i32 4236, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 287, 
		i32 47, 
		i32 u0x02000086, 
		i32 287, 
		i32 46
	}
], align 4

@java_type_names = dso_local local_unnamed_addr constant [6775 x i8] c"javax/microedition/khronos/opengles/GL\00android/database/DataSetObserver\00android/widget/AbsListView\00android/widget/AdapterView\00android/widget/AdapterView$OnItemClickListener\00mono/android/widget/AdapterView_OnItemClickListenerImplementor\00android/widget/BaseAdapter\00android/widget/TextView\00android/widget/TextView$OnEditorActionListener\00mono/android/widget/TextView_OnEditorActionListenerImplementor\00android/widget/AbsSeekBar\00android/widget/Button\00android/widget/CheckBox\00android/widget/CompoundButton\00android/widget/EditText\00android/widget/FrameLayout\00android/widget/FrameLayout$LayoutParams\00android/widget/Adapter\00android/widget/ListAdapter\00android/widget/LinearLayout\00android/widget/LinearLayout$LayoutParams\00android/widget/ListView\00android/widget/ProgressBar\00android/widget/ScrollView\00android/widget/SeekBar\00android/widget/SeekBar$OnSeekBarChangeListener\00mono/android/widget/SeekBar_OnSeekBarChangeListenerImplementor\00android/util/DisplayMetrics\00android/util/AttributeSet\00mono/android/text/TextWatcherImplementor\00android/text/Editable\00android/text/GetChars\00android/text/InputFilter\00android/text/NoCopySpan\00android/text/Spannable\00android/text/Spanned\00android/text/TextWatcher\00android/text/TextUtils\00android/text/TextUtils$TruncateAt\00android/os/Handler\00android/os/BaseBundle\00android/os/Binder\00android/os/Build\00android/os/Build$VERSION\00android/os/Bundle\00android/os/CancellationSignal\00android/os/IBinder$DeathRecipient\00android/os/IBinder\00android/os/IBinder$FrozenStateChangeCallback\00android/os/IInterface\00android/os/Looper\00android/os/Parcel\00android/os/PersistableBundle\00android/media/MediaPlayer\00android/media/MediaPlayer$OnCompletionListener\00mono/android/media/MediaPlayer_OnCompletionListenerImplementor\00android/media/MediaPlayer$OnErrorListener\00mono/android/media/MediaPlayer_OnErrorListenerImplementor\00android/media/MediaPlayer$OnPreparedListener\00mono/android/media/MediaPlayer_OnPreparedListenerImplementor\00android/media/AudioAttributes\00android/media/AudioAttributes$Builder\00android/media/MediaMetadata\00android/media/MediaMetadata$Builder\00android/media/session/MediaSession\00android/media/session/MediaSession$Callback\00android/media/session/MediaSession$Token\00android/media/session/PlaybackState\00android/media/session/PlaybackState$Builder\00android/animation/Animator\00android/animation/ValueAnimator\00android/animation/ValueAnimator$AnimatorUpdateListener\00mono/android/animation/ValueAnimator_AnimatorUpdateListenerImplementor\00android/animation/TimeInterpolator\00android/view/View\00android/view/View$OnApplyWindowInsetsListener\00android/view/View$OnClickListener\00mono/android/view/View_OnClickListenerImplementor\00android/view/View$OnLayoutChangeListener\00mono/android/view/View_OnLayoutChangeListenerImplementor\00android/view/KeyEvent\00android/view/Window\00android/view/ContextThemeWrapper\00android/view/InputEvent\00android/view/WindowInsetsAnimationController\00android/view/WindowInsetsAnimationControlListener\00android/view/WindowInsetsController\00android/view/WindowInsetsController$OnControllableInsetsChangedListener\00android/view/ViewGroup\00android/view/ViewGroup$LayoutParams\00android/view/ViewGroup$MarginLayoutParams\00android/view/ViewOutlineProvider\00android/view/ViewPropertyAnimator\00android/view/WindowInsets\00android/view/WindowInsets$Type\00android/view/animation/BaseInterpolator\00android/view/animation/DecelerateInterpolator\00android/view/animation/Interpolator\00android/view/animation/LinearInterpolator\00android/view/animation/OvershootInterpolator\00mono/android/runtime/InputStreamAdapter\00java/util/Collection\00java/util/HashMap\00java/util/ArrayList\00mono/android/runtime/JavaObject\00android/runtime/JavaProxyThrowable\00java/util/HashSet\00mono/android/runtime/OutputStreamAdapter\00android/net/ConnectivityManager\00android/net/Network\00android/net/NetworkCapabilities\00android/net/Uri\00android/graphics/Bitmap\00android/graphics/Canvas\00android/graphics/Insets\00android/graphics/Paint\00android/graphics/RadialGradient\00android/graphics/RenderEffect\00android/graphics/Shader\00android/graphics/Shader$TileMode\00android/graphics/Typeface\00android/graphics/drawable/Drawable\00android/graphics/drawable/LayerDrawable\00android/graphics/drawable/GradientDrawable\00android/graphics/drawable/GradientDrawable$Orientation\00android/graphics/drawable/Icon\00android/content/Context\00android/content/Intent\00android/content/ComponentName\00android/content/ContextWrapper\00android/content/ServiceConnection\00android/content/SharedPreferences$Editor\00android/content/SharedPreferences$OnSharedPreferenceChangeListener\00android/content/SharedPreferences\00android/content/res/AssetManager\00android/content/res/ColorStateList\00android/content/res/Configuration\00android/content/res/Resources\00android/content/pm/ApplicationInfo\00android/content/pm/PackageItemInfo\00android/app/Activity\00android/app/Application\00android/app/Notification\00android/app/Notification$Action\00android/app/Notification$Action$Builder\00android/app/Notification$Builder\00android/app/Notification$MediaStyle\00android/app/Notification$Style\00android/app/NotificationManager\00android/app/NotificationChannel\00android/app/PendingIntent\00android/app/Service\00java/nio/channels/FileChannel\00java/nio/channels/spi/AbstractInterruptibleChannel\00java/io/File\00java/io/FileDescriptor\00java/io/FileInputStream\00java/io/InputStream\00java/io/IOException\00java/io/OutputStream\00java/util/Iterator\00java/util/function/Consumer\00java/util/concurrent/Executor\00java/lang/Boolean\00java/lang/Byte\00java/lang/Character\00java/lang/Class\00java/lang/ClassNotFoundException\00java/lang/Double\00java/lang/Exception\00java/lang/Float\00java/lang/CharSequence\00java/lang/Integer\00java/lang/Long\00java/lang/Object\00java/lang/RuntimeException\00java/lang/Short\00java/lang/String\00java/lang/Thread\00mono/java/lang/RunnableImplementor\00java/lang/Throwable\00java/lang/AbstractMethodError\00java/lang/ClassCastException\00java/lang/ClassLoader\00java/lang/Enum\00java/lang/Error\00java/lang/Appendable\00java/lang/IllegalArgumentException\00java/lang/IllegalStateException\00java/lang/IncompatibleClassChangeError\00java/lang/IndexOutOfBoundsException\00java/lang/Runnable\00java/lang/System\00java/lang/LinkageError\00java/lang/NoClassDefFoundError\00java/lang/NullPointerException\00java/lang/Number\00java/lang/ReflectiveOperationException\00java/lang/StackTraceElement\00java/lang/ThreadGroup\00java/lang/UnsupportedOperationException\00mono/android/TypeManager\00[Ljava/lang/Object;\00[Z\00[B\00[C\00[S\00[I\00[J\00[F\00[D\00net/dot/jni/internal/JavaProxyObject\00net/dot/jni/internal/JavaProxyThrowable\00net/dot/jni/ManagedPeer\00crc6490d40a648f97dcb7/LiquidBackdropView\00crc6490d40a648f97dcb7/WaveServiceConnection\00crc6490d40a648f97dcb7/TrackListAdapter\00crc6490d40a648f97dcb7/ArtistListAdapter\00crc6490d40a648f97dcb7/SystemBarInsetsListener\00crc6490d40a648f97dcb7/MainActivity\00crc6490d40a648f97dcb7/WaveServiceBinder\00crc6490d40a648f97dcb7/WaveMediaSessionCallback\00crc6490d40a648f97dcb7/WavePlaybackService\00", align 1

@java_type_names_size = dso_local local_unnamed_addr constant i64 6775, align 8

@managed_type_names = dso_local local_unnamed_addr constant [9817 x i8] c"Javax.Microedition.Khronos.Opengles.IGL\00Android.Database.DataSetObserver\00Android.Widget.AbsListView\00Android.Widget.AdapterView\00Android.Widget.AdapterView+IOnItemClickListener\00Android.Widget.AdapterView+IOnItemClickListenerImplementor\00Android.Widget.BaseAdapter`1\00Android.Widget.TextView\00Android.Widget.TextView+IOnEditorActionListener\00Android.Widget.TextView+IOnEditorActionListenerImplementor\00Android.Widget.AbsSeekBar\00Android.Widget.Button\00Android.Widget.CheckBox\00Android.Widget.CompoundButton\00Android.Widget.EditText\00Android.Widget.FrameLayout\00Android.Widget.FrameLayout+LayoutParams\00Android.Widget.IAdapter\00Android.Widget.IListAdapter\00Android.Widget.LinearLayout\00Android.Widget.LinearLayout+LayoutParams\00Android.Widget.ListView\00Android.Widget.ProgressBar\00Android.Widget.ScrollView\00Android.Widget.SeekBar\00Android.Widget.SeekBar+IOnSeekBarChangeListener\00Android.Widget.SeekBar+IOnSeekBarChangeListenerImplementor\00Android.Util.DisplayMetrics\00Android.Util.IAttributeSet\00Android.Text.TextWatcherImplementor\00Android.Text.IEditable\00Android.Text.IGetChars\00Android.Text.IInputFilter\00Android.Text.INoCopySpan\00Android.Text.ISpannable\00Android.Text.ISpanned\00Android.Text.ITextWatcher\00Android.Text.TextUtils\00Android.Text.TextUtils+TruncateAt\00Android.OS.Handler\00Android.OS.BaseBundle\00Android.OS.Binder\00Android.OS.Build\00Android.OS.Build+VERSION\00Android.OS.Bundle\00Android.OS.CancellationSignal\00Android.OS.IBinderDeathRecipient\00Android.OS.IBinder\00Android.OS.IBinder+IFrozenStateChangeCallback\00Android.OS.IInterface\00Android.OS.Looper\00Android.OS.Parcel\00Android.OS.PersistableBundle\00Android.Media.MediaPlayer\00Android.Media.MediaPlayer+IOnCompletionListener\00Android.Media.MediaPlayer+IOnCompletionListenerImplementor\00Android.Media.MediaPlayer+IOnErrorListener\00Android.Media.MediaPlayer+IOnErrorListenerImplementor\00Android.Media.MediaPlayer+IOnPreparedListener\00Android.Media.MediaPlayer+IOnPreparedListenerImplementor\00Android.Media.AudioAttributes\00Android.Media.AudioAttributes+Builder\00Android.Media.MediaMetadata\00Android.Media.MediaMetadata+Builder\00Android.Media.Session.MediaSession\00Android.Media.Session.MediaSession+Callback\00Android.Media.Session.MediaSession+Token\00Android.Media.Session.PlaybackState\00Android.Media.Session.PlaybackState+Builder\00Android.Animation.Animator\00Android.Animation.ValueAnimator\00Android.Animation.ValueAnimator+IAnimatorUpdateListener\00Android.Animation.ValueAnimator+IAnimatorUpdateListenerImplementor\00Android.Animation.ITimeInterpolator\00Android.Views.View\00Android.Views.View+IOnApplyWindowInsetsListener\00Android.Views.View+IOnClickListener\00Android.Views.View+IOnClickListenerImplementor\00Android.Views.View+IOnLayoutChangeListener\00Android.Views.View+IOnLayoutChangeListenerImplementor\00Android.Views.KeyEvent\00Android.Views.Window\00Android.Views.ContextThemeWrapper\00Android.Views.InputEvent\00Android.Views.IWindowInsetsAnimationController\00Android.Views.IWindowInsetsAnimationControlListener\00Android.Views.IWindowInsetsController\00Android.Views.IWindowInsetsController+IOnControllableInsetsChangedListener\00Android.Views.ViewGroup\00Android.Views.ViewGroup+LayoutParams\00Android.Views.ViewGroup+MarginLayoutParams\00Android.Views.ViewOutlineProvider\00Android.Views.ViewPropertyAnimator\00Android.Views.WindowInsets\00Android.Views.WindowInsets+Type\00Android.Views.Animations.BaseInterpolator\00Android.Views.Animations.DecelerateInterpolator\00Android.Views.Animations.IInterpolator\00Android.Views.Animations.LinearInterpolator\00Android.Views.Animations.OvershootInterpolator\00Android.Runtime.InputStreamAdapter\00Android.Runtime.JavaCollection\00Android.Runtime.JavaDictionary\00Android.Runtime.JavaList\00Android.Runtime.JavaObject\00Android.Runtime.JavaProxyThrowable\00Android.Runtime.JavaSet\00Android.Runtime.OutputStreamAdapter\00Android.Net.ConnectivityManager\00Android.Net.Network\00Android.Net.NetworkCapabilities\00Android.Net.Uri\00Android.Graphics.Bitmap\00Android.Graphics.Canvas\00Android.Graphics.Insets\00Android.Graphics.Paint\00Android.Graphics.RadialGradient\00Android.Graphics.RenderEffect\00Android.Graphics.Shader\00Android.Graphics.Shader+TileMode\00Android.Graphics.Typeface\00Android.Graphics.Drawables.Drawable\00Android.Graphics.Drawables.LayerDrawable\00Android.Graphics.Drawables.GradientDrawable\00Android.Graphics.Drawables.GradientDrawable+Orientation\00Android.Graphics.Drawables.Icon\00Android.Content.Context\00Android.Content.Intent\00Android.Content.ComponentName\00Android.Content.ContextWrapper\00Android.Content.IServiceConnection\00Android.Content.ISharedPreferencesEditor\00Android.Content.ISharedPreferencesOnSharedPreferenceChangeListener\00Android.Content.ISharedPreferences\00Android.Content.Res.AssetManager\00Android.Content.Res.ColorStateList\00Android.Content.Res.Configuration\00Android.Content.Res.Resources\00Android.Content.PM.ApplicationInfo\00Android.Content.PM.PackageItemInfo\00Android.App.Activity\00Android.App.Application\00Android.App.Notification\00Android.App.Notification+Action\00Android.App.Notification+Action+Builder\00Android.App.Notification+Builder\00Android.App.Notification+MediaStyle\00Android.App.Notification+Style\00Android.App.NotificationManager\00Android.App.NotificationChannel\00Android.App.PendingIntent\00Android.App.Service\00Java.Nio.Channels.FileChannel\00Java.Nio.Channels.Spi.AbstractInterruptibleChannel\00Java.IO.File\00Java.IO.FileDescriptor\00Java.IO.FileInputStream\00Java.IO.InputStream\00Java.IO.IOException\00Java.IO.OutputStream\00Java.Util.IIterator\00Java.Util.Functions.IConsumer\00Java.Util.Concurrent.IExecutor\00Java.Lang.Boolean\00Java.Lang.Byte\00Java.Lang.Character\00Java.Lang.Class\00Java.Lang.ClassNotFoundException\00Java.Lang.Double\00Java.Lang.Exception\00Java.Lang.Float\00Java.Lang.ICharSequence\00Java.Lang.Integer\00Java.Lang.Long\00Java.Lang.Object\00Java.Lang.RuntimeException\00Java.Lang.Short\00Java.Lang.String\00Java.Lang.Thread\00Java.Lang.Thread+RunnableImplementor\00Java.Lang.Throwable\00Java.Lang.AbstractMethodError\00Java.Lang.ClassCastException\00Java.Lang.ClassLoader\00Java.Lang.Enum\00Java.Lang.Error\00Java.Lang.IAppendable\00Java.Lang.IllegalArgumentException\00Java.Lang.IllegalStateException\00Java.Lang.IncompatibleClassChangeError\00Java.Lang.IndexOutOfBoundsException\00Java.Lang.IRunnable\00Java.Lang.JavaSystem\00Java.Lang.LinkageError\00Java.Lang.NoClassDefFoundError\00Java.Lang.NullPointerException\00Java.Lang.Number\00Java.Lang.ReflectiveOperationException\00Java.Lang.StackTraceElement\00Java.Lang.ThreadGroup\00Java.Lang.UnsupportedOperationException\00Java.Interop.TypeManager+JavaTypeManager\00Java.Interop.JavaArray`1\00Java.Interop.JavaBooleanArray\00Java.Interop.JavaSByteArray\00Java.Interop.JavaCharArray\00Java.Interop.JavaInt16Array\00Java.Interop.JavaInt32Array\00Java.Interop.JavaInt64Array\00Java.Interop.JavaSingleArray\00Java.Interop.JavaDoubleArray\00Java.Interop.JavaProxyObject\00Java.Interop.JavaProxyThrowable\00Java.Interop.ManagedPeer\00Wave.LiquidBackdropView\00Wave.WaveServiceConnection\00Wave.TrackListAdapter\00Wave.ArtistListAdapter\00Wave.SystemBarInsetsListener\00Wave.MainActivity\00Wave.WaveServiceBinder\00Wave.WaveMediaSessionCallback\00Wave.WavePlaybackService\00Java.Interop.JavaException\00Java.Interop.JavaObject\00Java.Interop.JavaPrimitiveArray`1\00Java.Interop.JavaObjectArray`1\00Javax.Microedition.Khronos.Opengles.IGLInvoker\00Android.Database.DataSetObserverInvoker\00Android.Widget.AbsListViewInvoker\00Android.Widget.AdapterView/IOnItemClickListenerInvoker\00Android.Widget.AdapterView`1\00Android.Widget.TextView/IOnEditorActionListenerInvoker\00Android.Widget.AbsSeekBarInvoker\00Android.Widget.AdapterViewInvoker\00Android.Widget.BaseAdapter\00Android.Widget.BaseAdapterInvoker\00Android.Widget.CompoundButtonInvoker\00Android.Widget.IAdapterInvoker\00Android.Widget.IListAdapterInvoker\00Android.Widget.SeekBar/IOnSeekBarChangeListenerInvoker\00Android.Util.IAttributeSetInvoker\00Android.Text.IEditableInvoker\00Android.Text.IGetCharsInvoker\00Android.Text.IInputFilterInvoker\00Android.Text.INoCopySpanInvoker\00Android.Text.ISpannableInvoker\00Android.Text.ISpannedInvoker\00Android.Text.ITextWatcherInvoker\00Android.OS.IBinderDeathRecipientInvoker\00Android.OS.IBinder/IFrozenStateChangeCallbackInvoker\00Android.OS.IBinderInvoker\00Android.OS.IInterfaceInvoker\00Android.Media.MediaPlayer/IOnCompletionListenerInvoker\00Android.Media.MediaPlayer/IOnErrorListenerInvoker\00Android.Media.MediaPlayer/IOnPreparedListenerInvoker\00Android.Media.Session.MediaSession/CallbackInvoker\00Android.Animation.ValueAnimator/IAnimatorUpdateListenerInvoker\00Android.Animation.AnimatorInvoker\00Android.Animation.ITimeInterpolatorInvoker\00Android.Views.View/IOnApplyWindowInsetsListenerInvoker\00Android.Views.View/IOnClickListenerInvoker\00Android.Views.View/IOnLayoutChangeListenerInvoker\00Android.Views.InputEventInvoker\00Android.Views.IWindowInsetsAnimationControllerInvoker\00Android.Views.IWindowInsetsAnimationControlListenerInvoker\00Android.Views.IWindowInsetsController/IOnControllableInsetsChangedListenerInvoker\00Android.Views.IWindowInsetsControllerInvoker\00Android.Views.ViewGroupInvoker\00Android.Views.ViewOutlineProviderInvoker\00Android.Views.WindowInvoker\00Android.Views.Animations.BaseInterpolatorInvoker\00Android.Views.Animations.IInterpolatorInvoker\00Android.Runtime.JavaCollection`1\00Android.Runtime.JavaDictionary`2\00Android.Runtime.JavaList`1\00Android.Runtime.JavaSet`1\00Android.Net.UriInvoker\00Android.Graphics.Drawables.DrawableInvoker\00Android.Content.ContextInvoker\00Android.Content.IServiceConnectionInvoker\00Android.Content.ISharedPreferencesEditorInvoker\00Android.Content.ISharedPreferencesOnSharedPreferenceChangeListenerInvoker\00Android.Content.ISharedPreferencesInvoker\00Android.App.Notification/StyleInvoker\00Android.App.ServiceInvoker\00Java.Nio.Channels.FileChannelInvoker\00Java.Nio.Channels.Spi.AbstractInterruptibleChannelInvoker\00Java.IO.InputStreamInvoker\00Java.IO.OutputStreamInvoker\00Java.Util.IIteratorInvoker\00Java.Util.Functions.IConsumerInvoker\00Java.Util.Concurrent.IExecutorInvoker\00Java.Lang.ClassLoaderInvoker\00Java.Lang.EnumInvoker\00Java.Lang.IAppendableInvoker\00Java.Lang.ICharSequenceInvoker\00Java.Lang.IRunnableInvoker\00Java.Lang.NumberInvoker\00", align 1

@managed_assembly_names = dso_local local_unnamed_addr constant [31 x i8] c"Java.Interop\00Mono.Android\00Wave\00", align 1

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
