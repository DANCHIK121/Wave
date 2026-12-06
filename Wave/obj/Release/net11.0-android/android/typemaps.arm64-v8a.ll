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

@java_type_count = dso_local local_unnamed_addr constant i32 190, align 4

@managed_to_java_map = dso_local local_unnamed_addr global [3 x %struct.TypeMapModule] [
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0x2a, i8 u0xc5, i8 u0xe5, i8 u0x4a, i8 u0x97, i8 u0x60, i8 u0x52, i8 u0x4e, i8 u0xbd, i8 u0xbf, i8 u0xee, i8 u0x32, i8 u0xc6, i8 u0x4e, i8 u0x0f, i8 u0x4b ], 
		i32 170, 
		i32 58, 
		i32 0, 
		i32 12, 
		i32 0, 
		i32 0
	},
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0x8f, i8 u0xcd, i8 u0x24, i8 u0xce, i8 u0xaf, i8 u0x15, i8 u0x9f, i8 u0x47, i8 u0x82, i8 u0x6d, i8 u0xbe, i8 u0xea, i8 u0x7c, i8 u0x82, i8 u0xd9, i8 u0xfb ], 
		i32 8, 
		i32 0, 
		i32 13, 
		i32 4, 
		i32 170, 
		i32 4294967295
	},
	%struct.TypeMapModule {
		[16 x i8] [ i8 u0xd0, i8 u0xf2, i8 u0xca, i8 u0x47, i8 u0x06, i8 u0xed, i8 u0x07, i8 u0x42, i8 u0x93, i8 u0xe9, i8 u0x15, i8 u0x8d, i8 u0xdf, i8 u0xe9, i8 u0x80, i8 u0x0c ], 
		i32 14, 
		i32 2, 
		i32 18, 
		i32 12, 
		i32 178, 
		i32 58
	}
], align 4

@java_to_managed_hashes = dso_local local_unnamed_addr constant [190 x i32] [
	i32 u0x05d9344a,
	i32 u0x07a4cf45,
	i32 u0x0870c629,
	i32 u0x0a8b9fa2,
	i32 u0x0cefc51d,
	i32 u0x0d593592,
	i32 u0x0e0bd5fe,
	i32 u0x0ef9da7e,
	i32 u0x0f990044,
	i32 u0x11075162,
	i32 u0x11e70a80,
	i32 u0x1379cf46,
	i32 u0x17966f54,
	i32 u0x18cc260c,
	i32 u0x1b07bc2a,
	i32 u0x1c4f2136,
	i32 u0x1c78a676,
	i32 u0x1d53391a,
	i32 u0x1e1c4c5b,
	i32 u0x20e3cb88,
	i32 u0x210ffdd5,
	i32 u0x2196504d,
	i32 u0x21eb4e1a,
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
	i32 u0x3458f402,
	i32 u0x34cb1075,
	i32 u0x351b11ea,
	i32 u0x37986ac9,
	i32 u0x39af8509,
	i32 u0x3ad2a434,
	i32 u0x3b6c522d,
	i32 u0x3e2cfcbb,
	i32 u0x404de8e5,
	i32 u0x40e69ffa,
	i32 u0x42226f3d,
	i32 u0x42806e97,
	i32 u0x428e37c5,
	i32 u0x44928ac8,
	i32 u0x452d91ee,
	i32 u0x45c3b637,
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
	i32 u0x59ebe6b7,
	i32 u0x5b789b20,
	i32 u0x5b99f603,
	i32 u0x5c46cf0f,
	i32 u0x5c9a0f47,
	i32 u0x5ce3f665,
	i32 u0x63b0cfdc,
	i32 u0x645f18d1,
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
	i32 u0x7afe67cd,
	i32 u0x7b24506e,
	i32 u0x7cb3837d,
	i32 u0x7cd4e04c,
	i32 u0x8044b6dc,
	i32 u0x809f0251,
	i32 u0x811ce4d6,
	i32 u0x837a4a19,
	i32 u0x84359543,
	i32 u0x8476db7f,
	i32 u0x872972c5,
	i32 u0x882f0430,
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
	i32 u0xa36d157f,
	i32 u0xa3b2e2b4,
	i32 u0xa417775f,
	i32 u0xa47dcbfc,
	i32 u0xa517666a,
	i32 u0xa7b1f929,
	i32 u0xa8eba636,
	i32 u0xa9fdd61b,
	i32 u0xaa99d9c0,
	i32 u0xab0ae324,
	i32 u0xade8bd07,
	i32 u0xae1c3dfa,
	i32 u0xaeeaa2ba,
	i32 u0xb2c0b546,
	i32 u0xb37f9d6a,
	i32 u0xb6a2eec6,
	i32 u0xb7da8da0,
	i32 u0xbad5f99a,
	i32 u0xbd11d918,
	i32 u0xc10f80fd,
	i32 u0xc20acd27,
	i32 u0xc260d6c3,
	i32 u0xc6ad4cd4,
	i32 u0xc8f9f1ee,
	i32 u0xc9018e26,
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
	i32 u0xda591c48,
	i32 u0xddd316f1,
	i32 u0xde37835b,
	i32 u0xe2576d5f,
	i32 u0xe53e6412,
	i32 u0xe61dce18,
	i32 u0xe63502a5,
	i32 u0xe65561f5,
	i32 u0xe96e8f1a,
	i32 u0xea53acd7,
	i32 u0xea7fa2e5,
	i32 u0xeab7e66d,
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

@modules_map_data = dso_local local_unnamed_addr constant [192 x %struct.TypeMapModuleEntry] [
			%struct.TypeMapModuleEntry {
		i32 u0x0090c23b, 
		i32 247, 
		i32 47, 
		i32 189
	},
	%struct.TypeMapModuleEntry {
		i32 u0x03e3db67, 
		i32 3120, 
		i32 40, 
		i32 76
	},
	%struct.TypeMapModuleEntry {
		i32 u0x05b39e22, 
		i32 1047, 
		i32 21, 
		i32 86
	},
	%struct.TypeMapModuleEntry {
		i32 u0x06f3fbc1, 
		i32 679, 
		i32 25, 
		i32 136
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0a3c7345, 
		i32 1211, 
		i32 16, 
		i32 180
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0ad80ecb, 
		i32 1323, 
		i32 45, 
		i32 187
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0bb7709a, 
		i32 1589, 
		i32 42, 
		i32 47
	},
	%struct.TypeMapModuleEntry {
		i32 u0x0e94b9ba, 
		i32 2673, 
		i32 26, 
		i32 58
	},
	%struct.TypeMapModuleEntry {
		i32 u0x122ba793, 
		i32 1304, 
		i32 18, 
		i32 101
	},
	%struct.TypeMapModuleEntry {
		i32 u0x12312abc, 
		i32 4118, 
		i32 14, 
		i32 99
	},
	%struct.TypeMapModuleEntry {
		i32 u0x16327e29, 
		i32 3263, 
		i32 32, 
		i32 38
	},
	%struct.TypeMapModuleEntry {
		i32 u0x172c2d9e, 
		i32 3054, 
		i32 30, 
		i32 68
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1787d288, 
		i32 4329, 
		i32 26, 
		i32 118
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1833c2ab, 
		i32 2895, 
		i32 23, 
		i32 113
	},
	%struct.TypeMapModuleEntry {
		i32 u0x185e43d7, 
		i32 1921, 
		i32 34, 
		i32 170
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2146e763, 
		i32 3395, 
		i32 34, 
		i32 89
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2583e456, 
		i32 728, 
		i32 47, 
		i32 161
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2af7058b, 
		i32 4100, 
		i32 17, 
		i32 5
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2ca97ddf, 
		i32 2919, 
		i32 25, 
		i32 54
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2d4ea97a, 
		i32 2827, 
		i32 19, 
		i32 158
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2f009280, 
		i32 1482, 
		i32 47, 
		i32 151
	},
	%struct.TypeMapModuleEntry {
		i32 u0x30ed9f1e, 
		i32 3898, 
		i32 12, 
		i32 9
	},
	%struct.TypeMapModuleEntry {
		i32 u0x30f61ba2, 
		i32 4575, 
		i32 21, 
		i32 67
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3154426a, 
		i32 3535, 
		i32 31, 
		i32 26
	},
	%struct.TypeMapModuleEntry {
		i32 u0x32e8e473, 
		i32 4522, 
		i32 21, 
		i32 132
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3313e4b9, 
		i32 3161, 
		i32 66, 
		i32 1
	},
	%struct.TypeMapModuleEntry {
		i32 u0x358ffe39, 
		i32 4559, 
		i32 15, 
		i32 181
	},
	%struct.TypeMapModuleEntry {
		i32 u0x36edca22, 
		i32 4463, 
		i32 29, 
		i32 160
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3a1e2841, 
		i32 2457, 
		i32 34, 
		i32 103
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3cb8c935, 
		i32 2586, 
		i32 30, 
		i32 49
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3d69258c, 
		i32 776, 
		i32 58, 
		i32 146
	},
	%struct.TypeMapModuleEntry {
		i32 u0x400c89c4, 
		i32 926, 
		i32 22, 
		i32 168
	},
	%struct.TypeMapModuleEntry {
		i32 u0x40103ac2, 
		i32 1118, 
		i32 33, 
		i32 79
	},
	%struct.TypeMapModuleEntry {
		i32 u0x40118985, 
		i32 2188, 
		i32 35, 
		i32 31
	},
	%struct.TypeMapModuleEntry {
		i32 u0x43cbbf2c, 
		i32 4703, 
		i32 35, 
		i32 152
	},
	%struct.TypeMapModuleEntry {
		i32 u0x457a5432, 
		i32 1193, 
		i32 17, 
		i32 63
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4727345b, 
		i32 480, 
		i32 26, 
		i32 156
	},
	%struct.TypeMapModuleEntry {
		i32 u0x481b3a2b, 
		i32 1956, 
		i32 43, 
		i32 176
	},
	%struct.TypeMapModuleEntry {
		i32 u0x494fd763, 
		i32 4389, 
		i32 16, 
		i32 162
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4a09af62, 
		i32 3430, 
		i32 34, 
		i32 167
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4a4f5a6a, 
		i32 60, 
		i32 26, 
		i32 153
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4bc3efc0, 
		i32 33, 
		i32 26, 
		i32 154
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4c835260, 
		i32 890, 
		i32 35, 
		i32 127
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4f139185, 
		i32 3998, 
		i32 20, 
		i32 69
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4f45321f, 
		i32 4882, 
		i32 38, 
		i32 149
	},
	%struct.TypeMapModuleEntry {
		i32 u0x53a3ac2b, 
		i32 1391, 
		i32 17, 
		i32 57
	},
	%struct.TypeMapModuleEntry {
		i32 u0x57cc8b83, 
		i32 949, 
		i32 22, 
		i32 185
	},
	%struct.TypeMapModuleEntry {
		i32 u0x58798862, 
		i32 652, 
		i32 26, 
		i32 143
	},
	%struct.TypeMapModuleEntry {
		i32 u0x59fe8a86, 
		i32 1228, 
		i32 24, 
		i32 182
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5becbcbf, 
		i32 4443, 
		i32 19, 
		i32 164
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5c4ff70f, 
		i32 3024, 
		i32 29, 
		i32 112
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5d73c9a5, 
		i32 507, 
		i32 23, 
		i32 137
	},
	%struct.TypeMapModuleEntry {
		i32 u0x643f186f, 
		i32 2041, 
		i32 35, 
		i32 64
	},
	%struct.TypeMapModuleEntry {
		i32 u0x645065c2, 
		i32 531, 
		i32 27, 
		i32 14
	},
	%struct.TypeMapModuleEntry {
		i32 u0x64c9854a, 
		i32 2648, 
		i32 24, 
		i32 126
	},
	%struct.TypeMapModuleEntry {
		i32 u0x65374da9, 
		i32 3607, 
		i32 32, 
		i32 43
	},
	%struct.TypeMapModuleEntry {
		i32 u0x67bcbbbd, 
		i32 4834, 
		i32 30, 
		i32 56
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6988dad3, 
		i32 1069, 
		i32 25, 
		i32 175
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71654ef4, 
		i32 4739, 
		i32 19, 
		i32 41
	},
	%struct.TypeMapModuleEntry {
		i32 u0x71e6fd1b, 
		i32 3365, 
		i32 29, 
		i32 165
	},
	%struct.TypeMapModuleEntry {
		i32 u0x721724ad, 
		i32 4971, 
		i32 39, 
		i32 131
	},
	%struct.TypeMapModuleEntry {
		i32 u0x72879948, 
		i32 4632, 
		i32 31, 
		i32 90
	},
	%struct.TypeMapModuleEntry {
		i32 u0x737a40c7, 
		i32 4493, 
		i32 28, 
		i32 10
	},
	%struct.TypeMapModuleEntry {
		i32 u0x74c3dc6d, 
		i32 4169, 
		i32 32, 
		i32 71
	},
	%struct.TypeMapModuleEntry {
		i32 u0x75204ff4, 
		i32 4133, 
		i32 19, 
		i32 144
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7732d02a, 
		i32 3676, 
		i32 30, 
		i32 122
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7ae0f373, 
		i32 3465, 
		i32 20, 
		i32 134
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c54d6ad, 
		i32 426, 
		i32 29, 
		i32 106
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c7d5c4f, 
		i32 2377, 
		i32 36, 
		i32 83
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7e8df79b, 
		i32 1819, 
		i32 37, 
		i32 2
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7e962720, 
		i32 2140, 
		i32 47, 
		i32 94
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7f19e6f4, 
		i32 3958, 
		i32 19, 
		i32 0
	},
	%struct.TypeMapModuleEntry {
		i32 u0x814f1e83, 
		i32 4544, 
		i32 14, 
		i32 16
	},
	%struct.TypeMapModuleEntry {
		i32 u0x81acec89, 
		i32 2077, 
		i32 43, 
		i32 19
	},
	%struct.TypeMapModuleEntry {
		i32 u0x81f97ddf, 
		i32 2353, 
		i32 23, 
		i32 39
	},
	%struct.TypeMapModuleEntry {
		i32 u0x85195bd7, 
		i32 4153, 
		i32 15, 
		i32 50
	},
	%struct.TypeMapModuleEntry {
		i32 u0x852d5f9b, 
		i32 2519, 
		i32 31, 
		i32 107
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87a2c8e3, 
		i32 1427, 
		i32 28, 
		i32 186
	},
	%struct.TypeMapModuleEntry {
		i32 u0x88ecc4a9, 
		i32 2735, 
		i32 23, 
		i32 32
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8a7fc8f7, 
		i32 705, 
		i32 22, 
		i32 138
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8af6fe12, 
		i32 3486, 
		i32 23, 
		i32 35
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8e0424ea, 
		i32 3978, 
		i32 19, 
		i32 178
	},
	%struct.TypeMapModuleEntry {
		i32 u0x8ea3b5b6, 
		i32 1023, 
		i32 23, 
		i32 142
	},
	%struct.TypeMapModuleEntry {
		i32 u0x929e8ac8, 
		i32 1456, 
		i32 25, 
		i32 82
	},
	%struct.TypeMapModuleEntry {
		i32 u0x93537357, 
		i32 2700, 
		i32 34, 
		i32 174
	},
	%struct.TypeMapModuleEntry {
		i32 u0x936dd9cd, 
		i32 4949, 
		i32 21, 
		i32 8
	},
	%struct.TypeMapModuleEntry {
		i32 u0x942f4831, 
		i32 1885, 
		i32 35, 
		i32 80
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94b84716, 
		i32 2294, 
		i32 33, 
		i32 40
	},
	%struct.TypeMapModuleEntry {
		i32 u0x96fca08a, 
		i32 2121, 
		i32 18, 
		i32 116
	},
	%struct.TypeMapModuleEntry {
		i32 u0x982452e2, 
		i32 1095, 
		i32 22, 
		i32 96
	},
	%struct.TypeMapModuleEntry {
		i32 u0x999371ad, 
		i32 4219, 
		i32 19, 
		i32 24
	},
	%struct.TypeMapModuleEntry {
		i32 u0x99fafaa0, 
		i32 354, 
		i32 25, 
		i32 28
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ace61cf, 
		i32 402, 
		i32 23, 
		i32 128
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ae32795, 
		i32 2759, 
		i32 35, 
		i32 88
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa0a05887, 
		i32 3510, 
		i32 24, 
		i32 11
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa1f71cdd, 
		i32 4239, 
		i32 15, 
		i32 74
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa288690f, 
		i32 4202, 
		i32 16, 
		i32 7
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa3c45b72, 
		i32 3797, 
		i32 19, 
		i32 60
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa41f59b0, 
		i32 3771, 
		i32 25, 
		i32 51
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa42d22f6, 
		i32 3001, 
		i32 22, 
		i32 188
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa4e7d0ad, 
		i32 2414, 
		i32 42, 
		i32 157
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa52fc5d6, 
		i32 87, 
		i32 47, 
		i32 135
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa5a11bec, 
		i32 2879, 
		i32 15, 
		i32 111
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa5b9c450, 
		i32 3707, 
		i32 31, 
		i32 46
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa7541f99, 
		i32 2945, 
		i32 31, 
		i32 62
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa77cf9fa, 
		i32 456, 
		i32 23, 
		i32 108
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa8fa6cea, 
		i32 2551, 
		i32 34, 
		i32 6
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa9520bd4, 
		i32 5011, 
		i32 40, 
		i32 81
	},
	%struct.TypeMapModuleEntry {
		i32 u0xadf2a923, 
		i32 2000, 
		i32 40, 
		i32 61
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb1a151d2, 
		i32 3847, 
		i32 50, 
		i32 115
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb1f4031c, 
		i32 2492, 
		i32 26, 
		i32 109
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb27b103f, 
		i32 1253, 
		i32 17, 
		i32 133
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb28a49ba, 
		i32 2847, 
		i32 31, 
		i32 59
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb2ab0590, 
		i32 972, 
		i32 25, 
		i32 33
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb40369bf, 
		i32 3640, 
		i32 35, 
		i32 92
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb46619ba, 
		i32 4297, 
		i32 14, 
		i32 27
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb56e9f10, 
		i32 4780, 
		i32 22, 
		i32 21
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb60240c5, 
		i32 998, 
		i32 24, 
		i32 110
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb7beaa8d, 
		i32 1732, 
		i32 56, 
		i32 77
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbbbc8cdf, 
		i32 135, 
		i32 58, 
		i32 150
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbbd1e2b5, 
		i32 3331, 
		i32 33, 
		i32 155
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbca69053, 
		i32 4921, 
		i32 27, 
		i32 183
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbce61e8c, 
		i32 223, 
		i32 23, 
		i32 100
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbecba261, 
		i32 559, 
		i32 27, 
		i32 117
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbedfaea5, 
		i32 628, 
		i32 23, 
		i32 97
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbf345395, 
		i32 4019, 
		i32 19, 
		i32 148
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc024b34d, 
		i32 2795, 
		i32 31, 
		i32 20
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc05f9ccb, 
		i32 4803, 
		i32 30, 
		i32 166
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc0b19fa2, 
		i32 295, 
		i32 58, 
		i32 52
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc14cdca5, 
		i32 1271, 
		i32 32, 
		i32 78
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc18b19bd, 
		i32 3934, 
		i32 23, 
		i32 145
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc1bb5212, 
		i32 1632, 
		i32 53, 
		i32 37
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc2565031, 
		i32 194, 
		i32 28, 
		i32 169
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc4b24238, 
		i32 4255, 
		i32 23, 
		i32 184
	},
	%struct.TypeMapModuleEntry {
		i32 u0xcd089b3f, 
		i32 4759, 
		i32 20, 
		i32 17
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd032dc84, 
		i32 3911, 
		i32 22, 
		i32 36
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd0c2300c, 
		i32 4312, 
		i32 16, 
		i32 85
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1937f7f, 
		i32 4406, 
		i32 36, 
		i32 66
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1be8352, 
		i32 3817, 
		i32 29, 
		i32 44
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd5ee5cbf, 
		i32 4039, 
		i32 29, 
		i32 104
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdab5df9b, 
		i32 4664, 
		i32 38, 
		i32 48
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdb01576b, 
		i32 863, 
		i32 26, 
		i32 18
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdc29b37c, 
		i32 2977, 
		i32 23, 
		i32 34
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdc29eb36, 
		i32 3567, 
		i32 39, 
		i32 140
	},
	%struct.TypeMapModuleEntry {
		i32 u0xde787564, 
		i32 1789, 
		i32 29, 
		i32 25
	},
	%struct.TypeMapModuleEntry {
		i32 u0xde9b7fa2, 
		i32 1409, 
		i32 17, 
		i32 141
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdf554921, 
		i32 2617, 
		i32 30, 
		i32 65
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe28c0bec, 
		i32 835, 
		i32 27, 
		i32 124
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe65e1932, 
		i32 587, 
		i32 40, 
		i32 13
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe6d12949, 
		i32 4372, 
		i32 16, 
		i32 55
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe6eab673, 
		i32 1152, 
		i32 18, 
		i32 84
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe77ad2ea, 
		i32 4356, 
		i32 15, 
		i32 29
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe7e37d0a, 
		i32 3228, 
		i32 34, 
		i32 22
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe9000e2b, 
		i32 1857, 
		i32 27, 
		i32 95
	},
	%struct.TypeMapModuleEntry {
		i32 u0xea4f6c83, 
		i32 4597, 
		i32 34, 
		i32 173
	},
	%struct.TypeMapModuleEntry {
		i32 u0xec4279b7, 
		i32 0, 
		i32 32, 
		i32 23
	},
	%struct.TypeMapModuleEntry {
		i32 u0xecb1af7e, 
		i32 3085, 
		i32 34, 
		i32 30
	},
	%struct.TypeMapModuleEntry {
		i32 u0xeeff84b4, 
		i32 4865, 
		i32 16, 
		i32 45
	},
	%struct.TypeMapModuleEntry {
		i32 u0xefccd2e9, 
		i32 1530, 
		i32 58, 
		i32 91
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf0c8a638, 
		i32 1686, 
		i32 45, 
		i32 177
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf19a7b41, 
		i32 1171, 
		i32 21, 
		i32 102
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf24bbe3a, 
		i32 380, 
		i32 21, 
		i32 172
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf3a5e091, 
		i32 2224, 
		i32 46, 
		i32 120
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf61e6075, 
		i32 2328, 
		i32 24, 
		i32 125
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf8082eec, 
		i32 2271, 
		i32 22, 
		i32 139
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfa2a0cd8, 
		i32 1369, 
		i32 21, 
		i32 114
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfa7d26e8, 
		i32 4279, 
		i32 17, 
		i32 159
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfd3563e7, 
		i32 3296, 
		i32 34, 
		i32 70
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfd646fae, 
		i32 3739, 
		i32 31, 
		i32 15
	},
	%struct.TypeMapModuleEntry {
		i32 u0xffa166c9, 
		i32 4069, 
		i32 30, 
		i32 72
	},

			%struct.TypeMapModuleEntry {
		i32 u0x13d47a47, 
		i32 5171, 
		i32 22, 
		i32 129
	},
	%struct.TypeMapModuleEntry {
		i32 u0x4621a70a, 
		i32 5079, 
		i32 21, 
		i32 75
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5bb01145, 
		i32 5194, 
		i32 29, 
		i32 53
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5f506d9f, 
		i32 5101, 
		i32 22, 
		i32 163
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9017a6b7, 
		i32 5224, 
		i32 24, 
		i32 130
	},
	%struct.TypeMapModuleEntry {
		i32 u0x91171c40, 
		i32 5052, 
		i32 26, 
		i32 147
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd7251ba3, 
		i32 5124, 
		i32 28, 
		i32 42
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe7e6fb39, 
		i32 5153, 
		i32 17, 
		i32 3
	},

			%struct.TypeMapModuleEntry {
		i32 u0x02e312e8, 
		i32 5530, 
		i32 31, 
		i32 123
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1c60d65b, 
		i32 5501, 
		i32 28, 
		i32 119
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2c1ea514, 
		i32 5249, 
		i32 24, 
		i32 4
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3ddfe9d6, 
		i32 5443, 
		i32 28, 
		i32 93
	},
	%struct.TypeMapModuleEntry {
		i32 u0x70a34fe7, 
		i32 5415, 
		i32 27, 
		i32 98
	},
	%struct.TypeMapModuleEntry {
		i32 u0x802a2de6, 
		i32 5562, 
		i32 24, 
		i32 121
	},
	%struct.TypeMapModuleEntry {
		i32 u0x95908164, 
		i32 5332, 
		i32 26, 
		i32 179
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa774c0fd, 
		i32 7714, 
		i32 26, 
		i32 164
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaae8e051, 
		i32 7741, 
		i32 23, 
		i32 85
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaba985a2, 
		i32 5304, 
		i32 27, 
		i32 87
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd1799a11, 
		i32 5472, 
		i32 28, 
		i32 73
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe1c9dfd3, 
		i32 5274, 
		i32 29, 
		i32 105
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf4c2835d, 
		i32 5387, 
		i32 27, 
		i32 12
	},
	%struct.TypeMapModuleEntry {
		i32 u0xf8ccd062, 
		i32 5359, 
		i32 27, 
		i32 171
	}
], align 4

@modules_duplicates_data = dso_local local_unnamed_addr constant [60 x %struct.TypeMapModuleEntry] [
			%struct.TypeMapModuleEntry {
		i32 u0x049194c8, 
		i32 6457, 
		i32 28, 
		i32 114
	},
	%struct.TypeMapModuleEntry {
		i32 u0x06396723, 
		i32 5996, 
		i32 34, 
		i32 14
	},
	%struct.TypeMapModuleEntry {
		i32 u0x07afb5b4, 
		i32 7603, 
		i32 28, 
		i32 67
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1336b9dd, 
		i32 6975, 
		i32 22, 
		i32 111
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1d96bb5f, 
		i32 7235, 
		i32 37, 
		i32 122
	},
	%struct.TypeMapModuleEntry {
		i32 u0x1fed1401, 
		i32 6431, 
		i32 25, 
		i32 101
	},
	%struct.TypeMapModuleEntry {
		i32 u0x240a140d, 
		i32 7690, 
		i32 23, 
		i32 45
	},
	%struct.TypeMapModuleEntry {
		i32 u0x250c970c, 
		i32 5833, 
		i32 33, 
		i32 153
	},
	%struct.TypeMapModuleEntry {
		i32 u0x2db42622, 
		i32 5965, 
		i32 30, 
		i32 137
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3573fd78, 
		i32 6856, 
		i32 32, 
		i32 49
	},
	%struct.TypeMapModuleEntry {
		i32 u0x39f4e2d2, 
		i32 6378, 
		i32 52, 
		i32 187
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3e63fe42, 
		i32 6150, 
		i32 29, 
		i32 185
	},
	%struct.TypeMapModuleEntry {
		i32 u0x3f10c419, 
		i32 5661, 
		i32 54, 
		i32 135
	},
	%struct.TypeMapModuleEntry {
		i32 u0x407aa31c, 
		i32 5627, 
		i32 33, 
		i32 154
	},
	%struct.TypeMapModuleEntry {
		i32 u0x43ac48b9, 
		i32 6793, 
		i32 31, 
		i32 125
	},
	%struct.TypeMapModuleEntry {
		i32 u0x50ba1123, 
		i32 5894, 
		i32 33, 
		i32 169
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5425d28a, 
		i32 6031, 
		i32 54, 
		i32 161
	},
	%struct.TypeMapModuleEntry {
		i32 u0x5a712091, 
		i32 6213, 
		i32 31, 
		i32 110
	},
	%struct.TypeMapModuleEntry {
		i32 u0x615608ea, 
		i32 5716, 
		i32 28, 
		i32 153
	},
	%struct.TypeMapModuleEntry {
		i32 u0x61f67d7d, 
		i32 7422, 
		i32 27, 
		i32 69
	},
	%struct.TypeMapModuleEntry {
		i32 u0x67e3bdbc, 
		i32 6305, 
		i32 32, 
		i32 175
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6cc60f9e, 
		i32 7029, 
		i32 41, 
		i32 30
	},
	%struct.TypeMapModuleEntry {
		i32 u0x6f6c1b5a, 
		i32 6889, 
		i32 32, 
		i32 65
	},
	%struct.TypeMapModuleEntry {
		i32 u0x73235636, 
		i32 6825, 
		i32 30, 
		i32 39
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7433310d, 
		i32 7119, 
		i32 73, 
		i32 1
	},
	%struct.TypeMapModuleEntry {
		i32 u0x746322db, 
		i32 5867, 
		i32 26, 
		i32 169
	},
	%struct.TypeMapModuleEntry {
		i32 u0x7c2f0b9c, 
		i32 6644, 
		i32 50, 
		i32 176
	},
	%struct.TypeMapModuleEntry {
		i32 u0x865c17ee, 
		i32 6180, 
		i32 32, 
		i32 33
	},
	%struct.TypeMapModuleEntry {
		i32 u0x86b155b5, 
		i32 7581, 
		i32 21, 
		i32 16
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87557b9b, 
		i32 7395, 
		i32 26, 
		i32 0
	},
	%struct.TypeMapModuleEntry {
		i32 u0x87b4e344, 
		i32 5928, 
		i32 36, 
		i32 106
	},
	%struct.TypeMapModuleEntry {
		i32 u0x94a42e96, 
		i32 7300, 
		i32 36, 
		i32 44
	},
	%struct.TypeMapModuleEntry {
		i32 u0x950812b4, 
		i32 5745, 
		i32 54, 
		i32 189
	},
	%struct.TypeMapModuleEntry {
		i32 u0x96220587, 
		i32 6276, 
		i32 28, 
		i32 86
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9636f087, 
		i32 6949, 
		i32 25, 
		i32 32
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9ad28e10, 
		i32 7337, 
		i32 57, 
		i32 115
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9b06f7e1, 
		i32 7552, 
		i32 28, 
		i32 132
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9dbf5e3f, 
		i32 7514, 
		i32 37, 
		i32 72
	},
	%struct.TypeMapModuleEntry {
		i32 u0x9e104827, 
		i32 6998, 
		i32 30, 
		i32 34
	},
	%struct.TypeMapModuleEntry {
		i32 u0xa2ca1f27, 
		i32 7477, 
		i32 36, 
		i32 104
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaa48c441, 
		i32 6338, 
		i32 39, 
		i32 78
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaee792e5, 
		i32 7663, 
		i32 26, 
		i32 41
	},
	%struct.TypeMapModuleEntry {
		i32 u0xaf8fbbbf, 
		i32 7450, 
		i32 26, 
		i32 148
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb137896d, 
		i32 6695, 
		i32 54, 
		i32 94
	},
	%struct.TypeMapModuleEntry {
		i32 u0xb8bbd734, 
		i32 5800, 
		i32 32, 
		i32 28
	},
	%struct.TypeMapModuleEntry {
		i32 u0xba7604e5, 
		i32 6245, 
		i32 30, 
		i32 142
	},
	%struct.TypeMapModuleEntry {
		i32 u0xbec55d28, 
		i32 7193, 
		i32 41, 
		i32 22
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc2fc5491, 
		i32 7071, 
		i32 47, 
		i32 76
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc3e1ba80, 
		i32 7632, 
		i32 30, 
		i32 184
	},
	%struct.TypeMapModuleEntry {
		i32 u0xc5d620e2, 
		i32 6750, 
		i32 42, 
		i32 31
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd5af311e, 
		i32 6541, 
		i32 49, 
		i32 47
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd6dc9343, 
		i32 6120, 
		i32 29, 
		i32 168
	},
	%struct.TypeMapModuleEntry {
		i32 u0xd7201931, 
		i32 7273, 
		i32 26, 
		i32 60
	},
	%struct.TypeMapModuleEntry {
		i32 u0xdddaef8f, 
		i32 6086, 
		i32 33, 
		i32 18
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe2becd8b, 
		i32 6922, 
		i32 26, 
		i32 126
	},
	%struct.TypeMapModuleEntry {
		i32 u0xe35e1fc9, 
		i32 6591, 
		i32 52, 
		i32 177
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfe5258f4, 
		i32 6486, 
		i32 54, 
		i32 151
	},
	%struct.TypeMapModuleEntry {
		i32 u0xfeb00079, 
		i32 5587, 
		i32 39, 
		i32 23
	},

			%struct.TypeMapModuleEntry {
		i32 u0x21239c95, 
		i32 7765, 
		i32 33, 
		i32 4
	},
	%struct.TypeMapModuleEntry {
		i32 u0xffe59a0c, 
		i32 7799, 
		i32 30, 
		i32 4
	}
], align 4

@java_to_managed_map = dso_local local_unnamed_addr constant [190 x %struct.TypeMapJava] [
	%struct.TypeMapJava {
		i32 0, 
		i32 3958, 
		i32 19, 
		i32 u0x02000191, 
		i32 3936, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3161, 
		i32 66, 
		i32 u0x02000164, 
		i32 3140, 
		i32 66
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1819, 
		i32 37, 
		i32 u0x020000e7, 
		i32 1830, 
		i32 37
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5153, 
		i32 17, 
		i32 u0x02000009, 
		i32 5170, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5249, 
		i32 24, 
		i32 u0x02000003, 
		i32 5334, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4100, 
		i32 17, 
		i32 u0x0200019c, 
		i32 4074, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2551, 
		i32 34, 
		i32 u0x02000123, 
		i32 2551, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4202, 
		i32 16, 
		i32 u0x020001a1, 
		i32 4176, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4949, 
		i32 21, 
		i32 u0x020001c8, 
		i32 4914, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3898, 
		i32 12, 
		i32 u0x0200018e, 
		i32 3876, 
		i32 12
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4493, 
		i32 28, 
		i32 u0x020001b0, 
		i32 4464, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3510, 
		i32 24, 
		i32 u0x02000175, 
		i32 3488, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5387, 
		i32 27, 
		i32 u0x0200003c, 
		i32 5366, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 587, 
		i32 40, 
		i32 u0x02000094, 
		i32 589, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 531, 
		i32 27, 
		i32 u0x02000091, 
		i32 534, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3739, 
		i32 31, 
		i32 u0x02000180, 
		i32 3717, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4544, 
		i32 14, 
		i32 u0x020001b3, 
		i32 4515, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4759, 
		i32 20, 
		i32 u0x020001c0, 
		i32 4728, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 863, 
		i32 26, 
		i32 u0x020000a6, 
		i32 868, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2077, 
		i32 43, 
		i32 u0x020000f3, 
		i32 2088, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2795, 
		i32 31, 
		i32 u0x0200014c, 
		i32 2776, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4780, 
		i32 22, 
		i32 u0x020001c1, 
		i32 4745, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3228, 
		i32 34, 
		i32 u0x02000166, 
		i32 3207, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 0, 
		i32 32, 
		i32 u0x0200006e, 
		i32 0, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4219, 
		i32 19, 
		i32 u0x020001a2, 
		i32 4193, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1789, 
		i32 29, 
		i32 u0x020000e6, 
		i32 1800, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3535, 
		i32 31, 
		i32 u0x02000176, 
		i32 3513, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4297, 
		i32 14, 
		i32 u0x020001a6, 
		i32 4270, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 354, 
		i32 25, 
		i32 u0x02000084, 
		i32 358, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4356, 
		i32 15, 
		i32 u0x020001a9, 
		i32 4329, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3085, 
		i32 34, 
		i32 u0x02000160, 
		i32 3065, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2188, 
		i32 35, 
		i32 u0x020000f8, 
		i32 2196, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2735, 
		i32 23, 
		i32 u0x02000135, 
		i32 2717, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 972, 
		i32 25, 
		i32 u0x020000b1, 
		i32 979, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2977, 
		i32 23, 
		i32 u0x02000158, 
		i32 2957, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3486, 
		i32 23, 
		i32 u0x02000174, 
		i32 3464, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3911, 
		i32 22, 
		i32 u0x0200018f, 
		i32 3889, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1632, 
		i32 53, 
		i32 u0x020000db, 
		i32 1636, 
		i32 57
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3263, 
		i32 32, 
		i32 u0x02000168, 
		i32 3241, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2353, 
		i32 23, 
		i32 u0x02000109, 
		i32 2359, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2294, 
		i32 33, 
		i32 u0x020000ff, 
		i32 2302, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4739, 
		i32 19, 
		i32 u0x020001be, 
		i32 4709, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5124, 
		i32 28, 
		i32 u0x02000008, 
		i32 5124, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3607, 
		i32 32, 
		i32 u0x02000178, 
		i32 3585, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3817, 
		i32 29, 
		i32 u0x0200018a, 
		i32 3795, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4865, 
		i32 16, 
		i32 u0x020001c4, 
		i32 4830, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3707, 
		i32 31, 
		i32 u0x0200017c, 
		i32 3685, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1589, 
		i32 42, 
		i32 u0x020000d8, 
		i32 1594, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4664, 
		i32 38, 
		i32 u0x020001bc, 
		i32 4634, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2586, 
		i32 30, 
		i32 u0x02000126, 
		i32 2591, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4153, 
		i32 15, 
		i32 u0x0200019f, 
		i32 4127, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3771, 
		i32 25, 
		i32 u0x02000183, 
		i32 3749, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 295, 
		i32 58, 
		i32 u0x02000080, 
		i32 295, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5194, 
		i32 29, 
		i32 u0x02000010, 
		i32 5245, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2919, 
		i32 25, 
		i32 u0x02000155, 
		i32 2900, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4372, 
		i32 16, 
		i32 u0x020001aa, 
		i32 4345, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4834, 
		i32 30, 
		i32 u0x020001c3, 
		i32 4799, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1391, 
		i32 17, 
		i32 u0x020000cf, 
		i32 1393, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2673, 
		i32 26, 
		i32 u0x02000133, 
		i32 2650, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2847, 
		i32 31, 
		i32 u0x0200014e, 
		i32 2828, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3797, 
		i32 19, 
		i32 u0x02000185, 
		i32 3775, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2000, 
		i32 40, 
		i32 u0x020000f0, 
		i32 2011, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2945, 
		i32 31, 
		i32 u0x02000157, 
		i32 2926, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1193, 
		i32 17, 
		i32 u0x020000c2, 
		i32 1195, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2041, 
		i32 35, 
		i32 u0x020000f2, 
		i32 2052, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2617, 
		i32 30, 
		i32 u0x02000128, 
		i32 2612, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4406, 
		i32 36, 
		i32 u0x020001ad, 
		i32 4379, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4575, 
		i32 21, 
		i32 u0x020001b6, 
		i32 4546, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3054, 
		i32 30, 
		i32 u0x0200015e, 
		i32 3034, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3998, 
		i32 20, 
		i32 u0x02000194, 
		i32 3976, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3296, 
		i32 34, 
		i32 u0x02000169, 
		i32 3274, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4169, 
		i32 32, 
		i32 u0x020001a0, 
		i32 4143, 
		i32 32
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4069, 
		i32 30, 
		i32 u0x0200019a, 
		i32 4044, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5472, 
		i32 28, 
		i32 u0x02000048, 
		i32 5375, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4239, 
		i32 15, 
		i32 u0x020001a3, 
		i32 4213, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5079, 
		i32 21, 
		i32 u0x02000006, 
		i32 5045, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3120, 
		i32 40, 
		i32 u0x02000162, 
		i32 3099, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1732, 
		i32 56, 
		i32 u0x020000de, 
		i32 1739, 
		i32 60
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1271, 
		i32 32, 
		i32 u0x020000c7, 
		i32 1273, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1118, 
		i32 33, 
		i32 u0x020000bf, 
		i32 1120, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1885, 
		i32 35, 
		i32 u0x020000ec, 
		i32 1896, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 5011, 
		i32 40, 
		i32 u0x020001e4, 
		i32 4976, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1456, 
		i32 25, 
		i32 u0x020000d4, 
		i32 1458, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2377, 
		i32 36, 
		i32 u0x0200010a, 
		i32 2382, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1152, 
		i32 18, 
		i32 u0x020000c0, 
		i32 1154, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4312, 
		i32 16, 
		i32 u0x020001a7, 
		i32 4285, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1047, 
		i32 21, 
		i32 u0x020000b8, 
		i32 1051, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5304, 
		i32 27, 
		i32 u0x02000030, 
		i32 5357, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2759, 
		i32 35, 
		i32 u0x02000141, 
		i32 2735, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3395, 
		i32 34, 
		i32 u0x0200016c, 
		i32 3373, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4632, 
		i32 31, 
		i32 u0x020001bb, 
		i32 4602, 
		i32 31
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1530, 
		i32 58, 
		i32 u0x020000d7, 
		i32 1531, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3640, 
		i32 35, 
		i32 u0x02000179, 
		i32 3618, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5443, 
		i32 28, 
		i32 u0x02000044, 
		i32 5372, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2140, 
		i32 47, 
		i32 u0x020000f6, 
		i32 2150, 
		i32 45
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1857, 
		i32 27, 
		i32 u0x020000eb, 
		i32 1868, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1095, 
		i32 22, 
		i32 u0x020000be, 
		i32 1097, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 628, 
		i32 23, 
		i32 u0x02000095, 
		i32 630, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5415, 
		i32 27, 
		i32 u0x02000040, 
		i32 5369, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4118, 
		i32 14, 
		i32 u0x0200019d, 
		i32 4092, 
		i32 14
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 223, 
		i32 23, 
		i32 u0x0200007c, 
		i32 224, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1304, 
		i32 18, 
		i32 u0x020000c9, 
		i32 1307, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1171, 
		i32 21, 
		i32 u0x020000c1, 
		i32 1173, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2457, 
		i32 34, 
		i32 u0x0200010d, 
		i32 2460, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4039, 
		i32 29, 
		i32 u0x02000198, 
		i32 4016, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5274, 
		i32 29, 
		i32 u0x0200002c, 
		i32 5354, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 426, 
		i32 29, 
		i32 u0x0200008b, 
		i32 430, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2519, 
		i32 31, 
		i32 u0x02000110, 
		i32 2520, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 456, 
		i32 23, 
		i32 u0x0200008d, 
		i32 460, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2492, 
		i32 26, 
		i32 u0x0200010f, 
		i32 2494, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 998, 
		i32 24, 
		i32 u0x020000b3, 
		i32 1004, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2879, 
		i32 15, 
		i32 u0x02000150, 
		i32 2860, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3024, 
		i32 29, 
		i32 u0x0200015c, 
		i32 3004, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2895, 
		i32 23, 
		i32 u0x02000154, 
		i32 2876, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1369, 
		i32 21, 
		i32 u0x020000cd, 
		i32 1371, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3847, 
		i32 50, 
		i32 u0x0200018c, 
		i32 3825, 
		i32 50
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2121, 
		i32 18, 
		i32 u0x020000f5, 
		i32 2132, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 559, 
		i32 27, 
		i32 u0x02000093, 
		i32 561, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4329, 
		i32 26, 
		i32 u0x020001a8, 
		i32 4302, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5501, 
		i32 28, 
		i32 u0x0200004b, 
		i32 5378, 
		i32 36
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2224, 
		i32 46, 
		i32 u0x020000fa, 
		i32 2230, 
		i32 49
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5562, 
		i32 24, 
		i32 u0x02000095, 
		i32 5455, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3676, 
		i32 30, 
		i32 u0x0200017a, 
		i32 3654, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5530, 
		i32 31, 
		i32 u0x0200004c, 
		i32 5415, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 835, 
		i32 27, 
		i32 u0x020000a5, 
		i32 840, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2328, 
		i32 24, 
		i32 u0x02000101, 
		i32 2335, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2648, 
		i32 24, 
		i32 u0x02000131, 
		i32 2630, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 890, 
		i32 35, 
		i32 u0x020000aa, 
		i32 894, 
		i32 40
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 402, 
		i32 23, 
		i32 u0x0200008a, 
		i32 406, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5171, 
		i32 22, 
		i32 u0x0200000f, 
		i32 5205, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5224, 
		i32 24, 
		i32 u0x02000011, 
		i32 5292, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4971, 
		i32 39, 
		i32 u0x020001c9, 
		i32 4936, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4522, 
		i32 21, 
		i32 u0x020001b1, 
		i32 4493, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1253, 
		i32 17, 
		i32 u0x020000c6, 
		i32 1255, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3465, 
		i32 20, 
		i32 u0x02000173, 
		i32 3443, 
		i32 20
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 87, 
		i32 47, 
		i32 u0x02000073, 
		i32 87, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 679, 
		i32 25, 
		i32 u0x02000098, 
		i32 681, 
		i32 25
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 507, 
		i32 23, 
		i32 u0x0200008f, 
		i32 511, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 705, 
		i32 22, 
		i32 u0x02000099, 
		i32 707, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2271, 
		i32 22, 
		i32 u0x020000fe, 
		i32 2280, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3567, 
		i32 39, 
		i32 u0x02000177, 
		i32 3545, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1409, 
		i32 17, 
		i32 u0x020000d0, 
		i32 1411, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1023, 
		i32 23, 
		i32 u0x020000b5, 
		i32 1028, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 652, 
		i32 26, 
		i32 u0x02000097, 
		i32 654, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4133, 
		i32 19, 
		i32 u0x0200019e, 
		i32 4107, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3934, 
		i32 23, 
		i32 u0x02000190, 
		i32 3912, 
		i32 23
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 776, 
		i32 58, 
		i32 u0x0200009f, 
		i32 777, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5052, 
		i32 26, 
		i32 u0x02000005, 
		i32 5001, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4019, 
		i32 19, 
		i32 u0x02000196, 
		i32 3997, 
		i32 18
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4882, 
		i32 38, 
		i32 u0x020001c6, 
		i32 4847, 
		i32 38
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 135, 
		i32 58, 
		i32 u0x02000076, 
		i32 134, 
		i32 62
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1482, 
		i32 47, 
		i32 u0x020000d5, 
		i32 1484, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4703, 
		i32 35, 
		i32 u0x020001bd, 
		i32 4673, 
		i32 35
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 60, 
		i32 26, 
		i32 u0x02000072, 
		i32 60, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 33, 
		i32 26, 
		i32 u0x02000070, 
		i32 33, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3331, 
		i32 33, 
		i32 u0x0200016a, 
		i32 3309, 
		i32 33
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 480, 
		i32 26, 
		i32 u0x0200008e, 
		i32 484, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2414, 
		i32 42, 
		i32 u0x0200010b, 
		i32 2418, 
		i32 41
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2827, 
		i32 19, 
		i32 u0x0200014d, 
		i32 2808, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4279, 
		i32 17, 
		i32 u0x020001a5, 
		i32 4252, 
		i32 17
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4463, 
		i32 29, 
		i32 u0x020001af, 
		i32 4434, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 728, 
		i32 47, 
		i32 u0x0200009a, 
		i32 730, 
		i32 46
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4389, 
		i32 16, 
		i32 u0x020001ac, 
		i32 4362, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 1, 
		i32 5101, 
		i32 22, 
		i32 u0x02000007, 
		i32 5084, 
		i32 39
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4443, 
		i32 19, 
		i32 u0x020001ae, 
		i32 4414, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3365, 
		i32 29, 
		i32 u0x0200016b, 
		i32 3343, 
		i32 29
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4803, 
		i32 30, 
		i32 u0x020001c2, 
		i32 4768, 
		i32 30
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3430, 
		i32 34, 
		i32 u0x0200016f, 
		i32 3408, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 926, 
		i32 22, 
		i32 u0x020000ab, 
		i32 935, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 194, 
		i32 28, 
		i32 u0x0200007b, 
		i32 197, 
		i32 26
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1921, 
		i32 34, 
		i32 u0x020000ed, 
		i32 1932, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5359, 
		i32 27, 
		i32 u0x02000038, 
		i32 5363, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 380, 
		i32 21, 
		i32 u0x02000089, 
		i32 384, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4597, 
		i32 34, 
		i32 u0x020001ba, 
		i32 4567, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 2700, 
		i32 34, 
		i32 u0x02000134, 
		i32 2682, 
		i32 34
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1069, 
		i32 25, 
		i32 u0x020000bb, 
		i32 1072, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1956, 
		i32 43, 
		i32 u0x020000ee, 
		i32 1967, 
		i32 43
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1686, 
		i32 45, 
		i32 u0x020000dc, 
		i32 1694, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3978, 
		i32 19, 
		i32 u0x02000193, 
		i32 3956, 
		i32 19
	},
	%struct.TypeMapJava {
		i32 2, 
		i32 5332, 
		i32 26, 
		i32 u0x02000034, 
		i32 5360, 
		i32 2
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1211, 
		i32 16, 
		i32 u0x020000c3, 
		i32 1213, 
		i32 16
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4559, 
		i32 15, 
		i32 u0x020001b5, 
		i32 4530, 
		i32 15
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1228, 
		i32 24, 
		i32 u0x020000c4, 
		i32 1230, 
		i32 24
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4921, 
		i32 27, 
		i32 u0x020001c7, 
		i32 4886, 
		i32 27
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 4255, 
		i32 23, 
		i32 u0x020001a4, 
		i32 4229, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 949, 
		i32 22, 
		i32 u0x020000ae, 
		i32 957, 
		i32 21
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1427, 
		i32 28, 
		i32 u0x020000d1, 
		i32 1429, 
		i32 28
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 1323, 
		i32 45, 
		i32 u0x020000ca, 
		i32 1326, 
		i32 44
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 3001, 
		i32 22, 
		i32 u0x02000159, 
		i32 2981, 
		i32 22
	},
	%struct.TypeMapJava {
		i32 0, 
		i32 247, 
		i32 47, 
		i32 u0x0200007d, 
		i32 248, 
		i32 46
	}
], align 4

@java_type_names = dso_local local_unnamed_addr constant [5479 x i8] c"android/database/DataSetObserver\00android/widget/AbsListView\00android/widget/AdapterView\00android/widget/AdapterView$OnItemClickListener\00mono/android/widget/AdapterView_OnItemClickListenerImplementor\00android/widget/BaseAdapter\00android/widget/TextView\00android/widget/TextView$OnEditorActionListener\00mono/android/widget/TextView_OnEditorActionListenerImplementor\00android/widget/AbsSeekBar\00android/widget/Button\00android/widget/CheckBox\00android/widget/CompoundButton\00android/widget/EditText\00android/widget/FrameLayout\00android/widget/Adapter\00android/widget/ListAdapter\00android/widget/LinearLayout\00android/widget/LinearLayout$LayoutParams\00android/widget/ListView\00android/widget/ProgressBar\00android/widget/ScrollView\00android/widget/SeekBar\00android/widget/SeekBar$OnSeekBarChangeListener\00mono/android/widget/SeekBar_OnSeekBarChangeListenerImplementor\00android/util/DisplayMetrics\00android/util/AttributeSet\00mono/android/text/TextWatcherImplementor\00android/text/Editable\00android/text/GetChars\00android/text/InputFilter\00android/text/NoCopySpan\00android/text/Spannable\00android/text/Spanned\00android/text/TextWatcher\00android/text/TextUtils\00android/text/TextUtils$TruncateAt\00android/os/Handler\00android/os/BaseBundle\00android/os/Binder\00android/os/Build\00android/os/Build$VERSION\00android/os/Bundle\00android/os/IBinder$DeathRecipient\00android/os/IBinder\00android/os/IBinder$FrozenStateChangeCallback\00android/os/IInterface\00android/os/Looper\00android/os/Parcel\00android/os/PersistableBundle\00android/media/MediaPlayer\00android/media/MediaPlayer$OnCompletionListener\00mono/android/media/MediaPlayer_OnCompletionListenerImplementor\00android/media/MediaPlayer$OnErrorListener\00mono/android/media/MediaPlayer_OnErrorListenerImplementor\00android/media/MediaPlayer$OnPreparedListener\00mono/android/media/MediaPlayer_OnPreparedListenerImplementor\00android/media/AudioAttributes\00android/media/AudioAttributes$Builder\00android/media/MediaMetadata\00android/media/MediaMetadata$Builder\00android/media/session/MediaSession\00android/media/session/MediaSession$Callback\00android/media/session/MediaSession$Token\00android/media/session/PlaybackState\00android/media/session/PlaybackState$Builder\00android/view/View\00android/view/View$OnApplyWindowInsetsListener\00android/view/View$OnClickListener\00mono/android/view/View_OnClickListenerImplementor\00android/view/KeyEvent\00android/view/ContextThemeWrapper\00android/view/InputEvent\00android/view/ViewGroup\00android/view/ViewGroup$LayoutParams\00android/view/ViewGroup$MarginLayoutParams\00android/view/ViewPropertyAnimator\00android/view/WindowInsets\00android/view/WindowInsets$Type\00mono/android/runtime/InputStreamAdapter\00java/util/Collection\00java/util/HashMap\00java/util/ArrayList\00mono/android/runtime/JavaObject\00android/runtime/JavaProxyThrowable\00java/util/HashSet\00mono/android/runtime/OutputStreamAdapter\00android/net/ConnectivityManager\00android/net/Network\00android/net/NetworkCapabilities\00android/net/Uri\00android/graphics/Insets\00android/graphics/Typeface\00android/graphics/drawable/Icon\00android/content/Context\00android/content/Intent\00android/content/ComponentName\00android/content/ContextWrapper\00android/content/ServiceConnection\00android/content/SharedPreferences$Editor\00android/content/SharedPreferences$OnSharedPreferenceChangeListener\00android/content/SharedPreferences\00android/content/res/AssetManager\00android/content/res/ColorStateList\00android/content/res/Configuration\00android/content/res/Resources\00android/content/pm/ApplicationInfo\00android/content/pm/PackageItemInfo\00android/app/Activity\00android/app/Application\00android/app/Notification\00android/app/Notification$Action\00android/app/Notification$Action$Builder\00android/app/Notification$Builder\00android/app/Notification$MediaStyle\00android/app/Notification$Style\00android/app/NotificationManager\00android/app/NotificationChannel\00android/app/PendingIntent\00android/app/Service\00java/nio/channels/FileChannel\00java/nio/channels/spi/AbstractInterruptibleChannel\00java/io/File\00java/io/FileDescriptor\00java/io/FileInputStream\00java/io/InputStream\00java/io/IOException\00java/io/OutputStream\00java/util/Iterator\00java/util/function/Consumer\00java/util/concurrent/Executor\00java/lang/Boolean\00java/lang/Byte\00java/lang/Character\00java/lang/Class\00java/lang/ClassNotFoundException\00java/lang/Double\00java/lang/Exception\00java/lang/Float\00java/lang/CharSequence\00java/lang/Integer\00java/lang/Long\00java/lang/Object\00java/lang/RuntimeException\00java/lang/Short\00java/lang/String\00java/lang/Thread\00mono/java/lang/RunnableImplementor\00java/lang/Throwable\00java/lang/AbstractMethodError\00java/lang/ClassCastException\00java/lang/ClassLoader\00java/lang/Enum\00java/lang/Error\00java/lang/Appendable\00java/lang/IllegalArgumentException\00java/lang/IllegalStateException\00java/lang/IncompatibleClassChangeError\00java/lang/IndexOutOfBoundsException\00java/lang/Runnable\00java/lang/System\00java/lang/LinkageError\00java/lang/NoClassDefFoundError\00java/lang/NullPointerException\00java/lang/Number\00java/lang/ReflectiveOperationException\00java/lang/StackTraceElement\00java/lang/ThreadGroup\00java/lang/UnsupportedOperationException\00mono/android/TypeManager\00crc6490d40a648f97dcb7/WaveServiceConnection\00crc6490d40a648f97dcb7/TrackListAdapter\00crc6490d40a648f97dcb7/ArtistListAdapter\00crc6490d40a648f97dcb7/SystemBarInsetsListener\00crc6490d40a648f97dcb7/MainActivity\00crc6490d40a648f97dcb7/WaveServiceBinder\00crc6490d40a648f97dcb7/WaveMediaSessionCallback\00crc6490d40a648f97dcb7/WavePlaybackService\00[Ljava/lang/Object;\00[Z\00[B\00[C\00[S\00[I\00[J\00[F\00[D\00net/dot/jni/internal/JavaProxyObject\00net/dot/jni/internal/JavaProxyThrowable\00net/dot/jni/ManagedPeer\00", align 1

@java_type_names_size = dso_local local_unnamed_addr constant i64 5479, align 8

@managed_type_names = dso_local local_unnamed_addr constant [7830 x i8] c"Android.Database.DataSetObserver\00Android.Widget.AbsListView\00Android.Widget.AdapterView\00Android.Widget.AdapterView+IOnItemClickListener\00Android.Widget.AdapterView+IOnItemClickListenerImplementor\00Android.Widget.BaseAdapter`1\00Android.Widget.TextView\00Android.Widget.TextView+IOnEditorActionListener\00Android.Widget.TextView+IOnEditorActionListenerImplementor\00Android.Widget.AbsSeekBar\00Android.Widget.Button\00Android.Widget.CheckBox\00Android.Widget.CompoundButton\00Android.Widget.EditText\00Android.Widget.FrameLayout\00Android.Widget.IAdapter\00Android.Widget.IListAdapter\00Android.Widget.LinearLayout\00Android.Widget.LinearLayout+LayoutParams\00Android.Widget.ListView\00Android.Widget.ProgressBar\00Android.Widget.ScrollView\00Android.Widget.SeekBar\00Android.Widget.SeekBar+IOnSeekBarChangeListener\00Android.Widget.SeekBar+IOnSeekBarChangeListenerImplementor\00Android.Util.DisplayMetrics\00Android.Util.IAttributeSet\00Android.Text.TextWatcherImplementor\00Android.Text.IEditable\00Android.Text.IGetChars\00Android.Text.IInputFilter\00Android.Text.INoCopySpan\00Android.Text.ISpannable\00Android.Text.ISpanned\00Android.Text.ITextWatcher\00Android.Text.TextUtils\00Android.Text.TextUtils+TruncateAt\00Android.OS.Handler\00Android.OS.BaseBundle\00Android.OS.Binder\00Android.OS.Build\00Android.OS.Build+VERSION\00Android.OS.Bundle\00Android.OS.IBinderDeathRecipient\00Android.OS.IBinder\00Android.OS.IBinder+IFrozenStateChangeCallback\00Android.OS.IInterface\00Android.OS.Looper\00Android.OS.Parcel\00Android.OS.PersistableBundle\00Android.Media.MediaPlayer\00Android.Media.MediaPlayer+IOnCompletionListener\00Android.Media.MediaPlayer+IOnCompletionListenerImplementor\00Android.Media.MediaPlayer+IOnErrorListener\00Android.Media.MediaPlayer+IOnErrorListenerImplementor\00Android.Media.MediaPlayer+IOnPreparedListener\00Android.Media.MediaPlayer+IOnPreparedListenerImplementor\00Android.Media.AudioAttributes\00Android.Media.AudioAttributes+Builder\00Android.Media.MediaMetadata\00Android.Media.MediaMetadata+Builder\00Android.Media.Session.MediaSession\00Android.Media.Session.MediaSession+Callback\00Android.Media.Session.MediaSession+Token\00Android.Media.Session.PlaybackState\00Android.Media.Session.PlaybackState+Builder\00Android.Views.View\00Android.Views.View+IOnApplyWindowInsetsListener\00Android.Views.View+IOnClickListener\00Android.Views.View+IOnClickListenerImplementor\00Android.Views.KeyEvent\00Android.Views.ContextThemeWrapper\00Android.Views.InputEvent\00Android.Views.ViewGroup\00Android.Views.ViewGroup+LayoutParams\00Android.Views.ViewGroup+MarginLayoutParams\00Android.Views.ViewPropertyAnimator\00Android.Views.WindowInsets\00Android.Views.WindowInsets+Type\00Android.Runtime.InputStreamAdapter\00Android.Runtime.JavaCollection\00Android.Runtime.JavaDictionary\00Android.Runtime.JavaList\00Android.Runtime.JavaObject\00Android.Runtime.JavaProxyThrowable\00Android.Runtime.JavaSet\00Android.Runtime.OutputStreamAdapter\00Android.Net.ConnectivityManager\00Android.Net.Network\00Android.Net.NetworkCapabilities\00Android.Net.Uri\00Android.Graphics.Insets\00Android.Graphics.Typeface\00Android.Graphics.Drawables.Icon\00Android.Content.Context\00Android.Content.Intent\00Android.Content.ComponentName\00Android.Content.ContextWrapper\00Android.Content.IServiceConnection\00Android.Content.ISharedPreferencesEditor\00Android.Content.ISharedPreferencesOnSharedPreferenceChangeListener\00Android.Content.ISharedPreferences\00Android.Content.Res.AssetManager\00Android.Content.Res.ColorStateList\00Android.Content.Res.Configuration\00Android.Content.Res.Resources\00Android.Content.PM.ApplicationInfo\00Android.Content.PM.PackageItemInfo\00Android.App.Activity\00Android.App.Application\00Android.App.Notification\00Android.App.Notification+Action\00Android.App.Notification+Action+Builder\00Android.App.Notification+Builder\00Android.App.Notification+MediaStyle\00Android.App.Notification+Style\00Android.App.NotificationManager\00Android.App.NotificationChannel\00Android.App.PendingIntent\00Android.App.Service\00Java.Nio.Channels.FileChannel\00Java.Nio.Channels.Spi.AbstractInterruptibleChannel\00Java.IO.File\00Java.IO.FileDescriptor\00Java.IO.FileInputStream\00Java.IO.InputStream\00Java.IO.IOException\00Java.IO.OutputStream\00Java.Util.IIterator\00Java.Util.Functions.IConsumer\00Java.Util.Concurrent.IExecutor\00Java.Lang.Boolean\00Java.Lang.Byte\00Java.Lang.Character\00Java.Lang.Class\00Java.Lang.ClassNotFoundException\00Java.Lang.Double\00Java.Lang.Exception\00Java.Lang.Float\00Java.Lang.ICharSequence\00Java.Lang.Integer\00Java.Lang.Long\00Java.Lang.Object\00Java.Lang.RuntimeException\00Java.Lang.Short\00Java.Lang.String\00Java.Lang.Thread\00Java.Lang.Thread+RunnableImplementor\00Java.Lang.Throwable\00Java.Lang.AbstractMethodError\00Java.Lang.ClassCastException\00Java.Lang.ClassLoader\00Java.Lang.Enum\00Java.Lang.Error\00Java.Lang.IAppendable\00Java.Lang.IllegalArgumentException\00Java.Lang.IllegalStateException\00Java.Lang.IncompatibleClassChangeError\00Java.Lang.IndexOutOfBoundsException\00Java.Lang.IRunnable\00Java.Lang.JavaSystem\00Java.Lang.LinkageError\00Java.Lang.NoClassDefFoundError\00Java.Lang.NullPointerException\00Java.Lang.Number\00Java.Lang.ReflectiveOperationException\00Java.Lang.StackTraceElement\00Java.Lang.ThreadGroup\00Java.Lang.UnsupportedOperationException\00Java.Interop.TypeManager+JavaTypeManager\00Wave.WaveServiceConnection\00Wave.TrackListAdapter\00Wave.ArtistListAdapter\00Wave.SystemBarInsetsListener\00Wave.MainActivity\00Wave.WaveServiceBinder\00Wave.WaveMediaSessionCallback\00Wave.WavePlaybackService\00Java.Interop.JavaArray`1\00Java.Interop.JavaBooleanArray\00Java.Interop.JavaSByteArray\00Java.Interop.JavaCharArray\00Java.Interop.JavaInt16Array\00Java.Interop.JavaInt32Array\00Java.Interop.JavaInt64Array\00Java.Interop.JavaSingleArray\00Java.Interop.JavaDoubleArray\00Java.Interop.JavaProxyObject\00Java.Interop.JavaProxyThrowable\00Java.Interop.ManagedPeer\00Android.Database.DataSetObserverInvoker\00Android.Widget.AbsListViewInvoker\00Android.Widget.AdapterView/IOnItemClickListenerInvoker\00Android.Widget.AdapterView`1\00Android.Widget.TextView/IOnEditorActionListenerInvoker\00Android.Widget.AbsSeekBarInvoker\00Android.Widget.AdapterViewInvoker\00Android.Widget.BaseAdapter\00Android.Widget.BaseAdapterInvoker\00Android.Widget.CompoundButtonInvoker\00Android.Widget.IAdapterInvoker\00Android.Widget.IListAdapterInvoker\00Android.Widget.SeekBar/IOnSeekBarChangeListenerInvoker\00Android.Util.IAttributeSetInvoker\00Android.Text.IEditableInvoker\00Android.Text.IGetCharsInvoker\00Android.Text.IInputFilterInvoker\00Android.Text.INoCopySpanInvoker\00Android.Text.ISpannableInvoker\00Android.Text.ISpannedInvoker\00Android.Text.ITextWatcherInvoker\00Android.OS.IBinderDeathRecipientInvoker\00Android.OS.IBinder/IFrozenStateChangeCallbackInvoker\00Android.OS.IBinderInvoker\00Android.OS.IInterfaceInvoker\00Android.Media.MediaPlayer/IOnCompletionListenerInvoker\00Android.Media.MediaPlayer/IOnErrorListenerInvoker\00Android.Media.MediaPlayer/IOnPreparedListenerInvoker\00Android.Media.Session.MediaSession/CallbackInvoker\00Android.Views.View/IOnApplyWindowInsetsListenerInvoker\00Android.Views.View/IOnClickListenerInvoker\00Android.Views.InputEventInvoker\00Android.Views.ViewGroupInvoker\00Android.Runtime.JavaCollection`1\00Android.Runtime.JavaDictionary`2\00Android.Runtime.JavaList`1\00Android.Runtime.JavaSet`1\00Android.Net.UriInvoker\00Android.Content.ContextInvoker\00Android.Content.IServiceConnectionInvoker\00Android.Content.ISharedPreferencesEditorInvoker\00Android.Content.ISharedPreferencesOnSharedPreferenceChangeListenerInvoker\00Android.Content.ISharedPreferencesInvoker\00Android.App.Notification/StyleInvoker\00Android.App.ServiceInvoker\00Java.Nio.Channels.FileChannelInvoker\00Java.Nio.Channels.Spi.AbstractInterruptibleChannelInvoker\00Java.IO.InputStreamInvoker\00Java.IO.OutputStreamInvoker\00Java.Util.IIteratorInvoker\00Java.Util.Functions.IConsumerInvoker\00Java.Util.Concurrent.IExecutorInvoker\00Java.Lang.ClassLoaderInvoker\00Java.Lang.EnumInvoker\00Java.Lang.IAppendableInvoker\00Java.Lang.ICharSequenceInvoker\00Java.Lang.IRunnableInvoker\00Java.Lang.NumberInvoker\00Java.Interop.JavaException\00Java.Interop.JavaObject\00Java.Interop.JavaPrimitiveArray`1\00Java.Interop.JavaObjectArray`1\00", align 1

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
