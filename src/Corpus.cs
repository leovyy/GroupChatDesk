using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;


static class Corpus {
    public const string Baseline=LocalData.S_Corpus_Baseline_1;
    public static string Hash(byte[] raw){
        using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(raw)).Replace("-","");
    }
    public static string Source(Book b,int i){if(b.World&&b.baseline)return b.legacyHashes[i];return Hash(Encoding.UTF8.GetBytes(b.questions[i]+"\n"+b.answers[i]));}
    class Hint {
        public string[] ids,keys;
        public Hint(string[] i,string[] k){ids=i;keys=k;}
    }
    public class Alias {
        public string id,word;
        public Alias(string i,string w){id=i;word=w;}
    }
    class Tip {
        public string category,text; public string[] keys;
        public Tip(string c,string[] k,string t){category=c;text=t;keys=k;}
    }
    static readonly Hint[] routes={
new Hint(new string[]{LocalData.S_Corpus_routes_1},new string[]{LocalData.S_Corpus_routes_2}),
new Hint(new string[]{LocalData.S_Corpus_routes_3},new string[]{LocalData.S_Corpus_routes_4,LocalData.S_Corpus_routes_5,"ios",LocalData.S_Corpus_routes_6}),
new Hint(new string[]{LocalData.S_Corpus_routes_7},new string[]{LocalData.S_Corpus_routes_8,LocalData.S_Corpus_routes_9}),
new Hint(new string[]{LocalData.S_Corpus_routes_10},new string[]{"win10",LocalData.S_Corpus_routes_11}),
new Hint(new string[]{LocalData.S_Corpus_routes_12,LocalData.S_Corpus_routes_13},new string[]{LocalData.S_Corpus_routes_14,LocalData.S_Corpus_routes_15,LocalData.S_Corpus_routes_16,LocalData.S_Corpus_routes_17}),
new Hint(new string[]{LocalData.S_Corpus_routes_18},new string[]{LocalData.S_Corpus_routes_19,LocalData.S_Corpus_routes_20,LocalData.S_Corpus_routes_21}),
new Hint(new string[]{LocalData.S_Corpus_routes_22,LocalData.S_Corpus_routes_23},new string[]{LocalData.S_Corpus_routes_24,LocalData.S_Corpus_routes_25,LocalData.S_Corpus_routes_26}),
new Hint(new string[]{LocalData.S_Corpus_routes_27},new string[]{LocalData.S_Corpus_routes_28,LocalData.S_Corpus_routes_29,LocalData.S_Corpus_routes_30,LocalData.S_Corpus_routes_31,LocalData.S_Corpus_routes_32}),
new Hint(new string[]{LocalData.S_Corpus_routes_33},new string[]{LocalData.S_Corpus_routes_34}),
new Hint(new string[]{LocalData.S_Corpus_routes_35},new string[]{LocalData.S_Corpus_routes_36,LocalData.S_Corpus_routes_37}),
new Hint(new string[]{LocalData.S_Corpus_routes_38},new string[]{LocalData.S_Corpus_routes_39}),
new Hint(new string[]{LocalData.S_Corpus_routes_40},new string[]{LocalData.S_Corpus_routes_41,LocalData.S_Corpus_routes_42}),
new Hint(new string[]{LocalData.S_Corpus_routes_13},new string[]{LocalData.S_Corpus_routes_43,LocalData.S_Corpus_routes_44}),
new Hint(new string[]{LocalData.S_Corpus_routes_45},new string[]{LocalData.S_Corpus_routes_46}),
new Hint(new string[]{LocalData.S_Corpus_routes_47,LocalData.S_Corpus_routes_48},new string[]{LocalData.S_Corpus_routes_49,LocalData.S_Corpus_routes_50,LocalData.S_Corpus_routes_51}),
new Hint(new string[]{LocalData.S_Corpus_routes_52},new string[]{LocalData.S_Corpus_routes_53}),
new Hint(new string[]{LocalData.S_Corpus_routes_54},new string[]{LocalData.S_Corpus_routes_55}),
new Hint(new string[]{LocalData.S_Corpus_routes_56},new string[]{LocalData.S_Corpus_routes_57}),
new Hint(new string[]{LocalData.S_Corpus_routes_58},new string[]{LocalData.S_Corpus_routes_59}),
new Hint(new string[]{LocalData.S_Corpus_routes_60},new string[]{LocalData.S_Corpus_routes_61,LocalData.S_Corpus_routes_62,LocalData.S_Corpus_routes_63,LocalData.S_Corpus_routes_64,LocalData.S_Corpus_routes_65}),
new Hint(new string[]{LocalData.S_Corpus_routes_66},new string[]{LocalData.S_Corpus_routes_67}),
new Hint(new string[]{LocalData.S_Corpus_routes_68},new string[]{LocalData.S_Corpus_routes_69,LocalData.S_Corpus_routes_70}),
new Hint(new string[]{LocalData.S_Corpus_routes_71},new string[]{LocalData.S_Corpus_routes_72,LocalData.S_Corpus_routes_73,LocalData.S_Corpus_routes_74}),
new Hint(new string[]{LocalData.S_Corpus_routes_75},new string[]{LocalData.S_Corpus_routes_76,LocalData.S_Corpus_routes_77}),
new Hint(new string[]{LocalData.S_Corpus_routes_78,LocalData.S_Corpus_routes_79},new string[]{LocalData.S_Corpus_routes_80,LocalData.S_Corpus_routes_81,LocalData.S_Corpus_routes_82,LocalData.S_Corpus_routes_83}),
new Hint(new string[]{LocalData.S_Corpus_routes_84,LocalData.S_Corpus_routes_79},new string[]{LocalData.S_Corpus_routes_85}),
new Hint(new string[]{LocalData.S_Corpus_routes_79},new string[]{LocalData.S_Corpus_routes_86}),
new Hint(new string[]{LocalData.S_Corpus_routes_87},new string[]{LocalData.S_Corpus_routes_88}),
new Hint(new string[]{LocalData.S_Corpus_routes_89},new string[]{LocalData.S_Corpus_routes_90}),
new Hint(new string[]{LocalData.S_Corpus_routes_91},new string[]{LocalData.S_Corpus_routes_92}),
new Hint(new string[]{LocalData.S_Corpus_routes_93},new string[]{LocalData.S_Corpus_routes_94,LocalData.S_Corpus_routes_95,LocalData.S_Corpus_routes_96}),
new Hint(new string[]{LocalData.S_Corpus_routes_97},new string[]{LocalData.S_Corpus_routes_98,LocalData.S_Corpus_routes_99}),
new Hint(new string[]{LocalData.S_Corpus_routes_100},new string[]{LocalData.S_Corpus_routes_101,LocalData.S_Corpus_routes_102,LocalData.S_Corpus_routes_103,LocalData.S_Corpus_routes_104,LocalData.S_Corpus_routes_105}),
new Hint(new string[]{LocalData.S_Corpus_routes_106},new string[]{LocalData.S_Corpus_routes_107,LocalData.S_Corpus_routes_108}),
new Hint(new string[]{LocalData.S_Corpus_routes_109},new string[]{LocalData.S_Corpus_routes_110}),
new Hint(new string[]{LocalData.S_Corpus_routes_111},new string[]{LocalData.S_Corpus_routes_112,LocalData.S_Corpus_routes_113,LocalData.S_Corpus_routes_114}),
new Hint(new string[]{LocalData.S_Corpus_routes_115},new string[]{LocalData.S_Corpus_routes_116}),
new Hint(new string[]{LocalData.S_Corpus_routes_117},new string[]{LocalData.S_Corpus_routes_118,LocalData.S_Corpus_routes_119}),
new Hint(new string[]{LocalData.S_Corpus_routes_120},new string[]{LocalData.S_Corpus_routes_121,LocalData.S_Corpus_routes_122,LocalData.S_Corpus_routes_123}),
new Hint(new string[]{LocalData.S_Corpus_routes_124},new string[]{LocalData.S_Corpus_routes_125,LocalData.S_Corpus_routes_126,LocalData.S_Corpus_routes_127}),
new Hint(new string[]{LocalData.S_Corpus_routes_128},new string[]{LocalData.S_Corpus_routes_129,LocalData.S_Corpus_routes_130,LocalData.S_Corpus_routes_131}),
new Hint(new string[]{LocalData.S_Corpus_routes_132},new string[]{LocalData.S_Corpus_routes_133,LocalData.S_Corpus_routes_134,LocalData.S_Corpus_routes_135,LocalData.S_Corpus_routes_136}),
new Hint(new string[]{LocalData.S_Corpus_routes_137},new string[]{LocalData.S_Corpus_routes_138}),
new Hint(new string[]{LocalData.S_Corpus_routes_139},new string[]{LocalData.S_Corpus_routes_140}),
new Hint(new string[]{LocalData.S_Corpus_routes_141},new string[]{LocalData.S_Corpus_routes_142}),
new Hint(new string[]{LocalData.S_Corpus_routes_143},new string[]{LocalData.S_Corpus_routes_144}),
new Hint(new string[]{LocalData.S_Corpus_routes_145},new string[]{LocalData.S_Corpus_routes_146,LocalData.S_Corpus_routes_147}),
new Hint(new string[]{LocalData.S_Corpus_routes_148},new string[]{LocalData.S_Corpus_routes_149,LocalData.S_Corpus_routes_150}),
new Hint(new string[]{LocalData.S_Corpus_routes_151},new string[]{LocalData.S_Corpus_routes_152}),
new Hint(new string[]{LocalData.S_Corpus_routes_153,LocalData.S_Corpus_routes_148},new string[]{LocalData.S_Corpus_routes_154}),
new Hint(new string[]{LocalData.S_Corpus_routes_155},new string[]{LocalData.S_Corpus_routes_156,LocalData.S_Corpus_routes_157}),
new Hint(new string[]{LocalData.S_Corpus_routes_158},new string[]{LocalData.S_Corpus_routes_159}),
new Hint(new string[]{LocalData.S_Corpus_routes_160},new string[]{LocalData.S_Corpus_routes_161,LocalData.S_Corpus_routes_162,LocalData.S_Corpus_routes_163}),
new Hint(new string[]{LocalData.S_Corpus_routes_164},new string[]{LocalData.S_Corpus_routes_165,LocalData.S_Corpus_routes_166,LocalData.S_Corpus_routes_167}),
new Hint(new string[]{LocalData.S_Corpus_routes_168},new string[]{LocalData.S_Corpus_routes_169,LocalData.S_Corpus_routes_170,LocalData.S_Corpus_routes_171,LocalData.S_Corpus_routes_172}),
new Hint(new string[]{LocalData.S_Corpus_routes_173},new string[]{LocalData.S_Corpus_routes_174}),
new Hint(new string[]{LocalData.S_Corpus_routes_175},new string[]{LocalData.S_Corpus_routes_176,LocalData.S_Corpus_routes_177}),
new Hint(new string[]{LocalData.S_Corpus_routes_178},new string[]{LocalData.S_Corpus_routes_179,LocalData.S_Corpus_routes_180}),
new Hint(new string[]{LocalData.S_Corpus_routes_181},new string[]{LocalData.S_Corpus_routes_182}),
new Hint(new string[]{LocalData.S_Corpus_routes_183},new string[]{LocalData.S_Corpus_routes_184,LocalData.S_Corpus_routes_185,LocalData.S_Corpus_routes_186}),
new Hint(new string[]{LocalData.S_Corpus_routes_187},new string[]{LocalData.S_Corpus_routes_188}),
new Hint(new string[]{LocalData.S_Corpus_routes_189},new string[]{LocalData.S_Corpus_routes_190,LocalData.S_Corpus_routes_191}),
new Hint(new string[]{LocalData.S_Corpus_routes_192},new string[]{LocalData.S_Corpus_routes_193,LocalData.S_Corpus_routes_194,LocalData.S_Corpus_routes_195,LocalData.S_Corpus_routes_196}),
new Hint(new string[]{LocalData.S_Corpus_routes_197},new string[]{LocalData.S_Corpus_routes_198}),
new Hint(new string[]{LocalData.S_Corpus_routes_199},new string[]{LocalData.S_Corpus_routes_200}),
new Hint(new string[]{LocalData.S_Corpus_routes_201},new string[]{LocalData.S_Corpus_routes_202,LocalData.S_Corpus_routes_203}),
new Hint(new string[]{LocalData.S_Corpus_routes_204},new string[]{LocalData.S_Corpus_routes_205,LocalData.S_Corpus_routes_206}),
new Hint(new string[]{LocalData.S_Corpus_routes_207},new string[]{LocalData.S_Corpus_routes_208,LocalData.S_Corpus_routes_209}),
new Hint(new string[]{LocalData.S_Corpus_routes_210},new string[]{LocalData.S_Corpus_routes_211,LocalData.S_Corpus_routes_212,LocalData.S_Corpus_routes_213,LocalData.S_Corpus_routes_214}),
new Hint(new string[]{LocalData.S_Corpus_routes_215},new string[]{LocalData.S_Corpus_routes_216,LocalData.S_Corpus_routes_217}),
new Hint(new string[]{LocalData.S_Corpus_routes_218},new string[]{LocalData.S_Corpus_routes_219}),
new Hint(new string[]{LocalData.S_Corpus_routes_220},new string[]{LocalData.S_Corpus_routes_221}),
new Hint(new string[]{LocalData.S_Corpus_routes_222},new string[]{LocalData.S_Corpus_routes_223,LocalData.S_Corpus_routes_224}),
new Hint(new string[]{LocalData.S_Corpus_routes_225},new string[]{LocalData.S_Corpus_routes_226}),
new Hint(new string[]{LocalData.S_Corpus_routes_227},new string[]{LocalData.S_Corpus_routes_228}),
new Hint(new string[]{LocalData.S_Corpus_routes_229},new string[]{LocalData.S_Corpus_routes_230}),
new Hint(new string[]{LocalData.S_Corpus_routes_231},new string[]{LocalData.S_Corpus_routes_232,LocalData.S_Corpus_routes_233,LocalData.S_Corpus_routes_234,LocalData.S_Corpus_routes_235}),
new Hint(new string[]{LocalData.S_Corpus_routes_236},new string[]{LocalData.S_Corpus_routes_237,LocalData.S_Corpus_routes_238,LocalData.S_Corpus_routes_239}),
new Hint(new string[]{LocalData.S_Corpus_routes_240},new string[]{LocalData.S_Corpus_routes_241}),
new Hint(new string[]{LocalData.S_Corpus_routes_242},new string[]{LocalData.S_Corpus_routes_243}),
new Hint(new string[]{LocalData.S_Corpus_routes_244},new string[]{LocalData.S_Corpus_routes_245,LocalData.S_Corpus_routes_246,LocalData.S_Corpus_routes_247}),
new Hint(new string[]{LocalData.S_Corpus_routes_248},new string[]{LocalData.S_Corpus_routes_249,LocalData.S_Corpus_routes_250,LocalData.S_Corpus_routes_251}),
new Hint(new string[]{LocalData.S_Corpus_routes_252},new string[]{LocalData.S_Corpus_routes_253,LocalData.S_Corpus_routes_254}),
    };
    public static readonly Alias[] forms={
new Alias(LocalData.S_Corpus_routes_168,LocalData.S_Corpus_forms_1),
new Alias(LocalData.S_Corpus_routes_168,LocalData.S_Corpus_forms_2),
new Alias(LocalData.S_Corpus_routes_168,LocalData.S_Corpus_forms_3),
new Alias(LocalData.S_Corpus_routes_168,LocalData.S_Corpus_forms_4),
new Alias(LocalData.S_Corpus_routes_168,LocalData.S_Corpus_forms_5),
new Alias(LocalData.S_Corpus_routes_168,LocalData.S_Corpus_forms_6),
new Alias(LocalData.S_Corpus_routes_100,LocalData.S_Corpus_forms_7),
new Alias(LocalData.S_Corpus_routes_100,LocalData.S_Corpus_forms_8),
new Alias(LocalData.S_Corpus_routes_100,LocalData.S_Corpus_forms_9),
new Alias(LocalData.S_Corpus_routes_100,LocalData.S_Corpus_forms_10),
new Alias(LocalData.S_Corpus_routes_100,LocalData.S_Corpus_forms_11),
new Alias(LocalData.S_Corpus_routes_60,LocalData.S_Corpus_forms_12),
new Alias(LocalData.S_Corpus_routes_60,LocalData.S_Corpus_forms_13),
new Alias(LocalData.S_Corpus_routes_60,LocalData.S_Corpus_forms_14),
new Alias(LocalData.S_Corpus_routes_58,LocalData.S_Corpus_forms_15),
new Alias(LocalData.S_Corpus_routes_58,LocalData.S_Corpus_forms_16),
new Alias(LocalData.S_Corpus_routes_93,LocalData.S_Corpus_forms_17),
new Alias(LocalData.S_Corpus_routes_93,LocalData.S_Corpus_forms_18),
new Alias(LocalData.S_Corpus_routes_93,LocalData.S_Corpus_forms_19),
new Alias(LocalData.S_Corpus_routes_178,LocalData.S_Corpus_forms_20),
new Alias(LocalData.S_Corpus_routes_178,LocalData.S_Corpus_forms_21),
new Alias(LocalData.S_Corpus_routes_178,LocalData.S_Corpus_forms_22),
new Alias(LocalData.S_Corpus_routes_178,LocalData.S_Corpus_forms_23),
new Alias(LocalData.S_Corpus_routes_178,LocalData.S_Corpus_forms_24),
new Alias(LocalData.S_Corpus_routes_178,LocalData.S_Corpus_forms_25),
new Alias(LocalData.S_Corpus_routes_84,LocalData.S_Corpus_forms_26),
new Alias(LocalData.S_Corpus_routes_84,LocalData.S_Corpus_forms_27),
new Alias(LocalData.S_Corpus_routes_164,LocalData.S_Corpus_forms_28),
new Alias(LocalData.S_Corpus_routes_164,LocalData.S_Corpus_forms_29),
new Alias(LocalData.S_Corpus_routes_183,LocalData.S_Corpus_forms_30),
new Alias(LocalData.S_Corpus_routes_183,LocalData.S_Corpus_forms_31),
new Alias(LocalData.S_Corpus_routes_139,LocalData.S_Corpus_forms_32),
new Alias(LocalData.S_Corpus_routes_139,LocalData.S_Corpus_forms_33),
new Alias(LocalData.S_Corpus_routes_132,LocalData.S_Corpus_forms_34),
new Alias(LocalData.S_Corpus_routes_132,LocalData.S_Corpus_forms_35),
new Alias(LocalData.S_Corpus_routes_148,LocalData.S_Corpus_forms_36),
new Alias(LocalData.S_Corpus_routes_148,LocalData.S_Corpus_forms_37),
new Alias(LocalData.S_Corpus_routes_27,LocalData.S_Corpus_forms_38),
new Alias(LocalData.S_Corpus_routes_27,LocalData.S_Corpus_forms_39),
new Alias(LocalData.S_Corpus_routes_10,LocalData.S_Corpus_forms_40),
new Alias(LocalData.S_Corpus_routes_12,LocalData.S_Corpus_forms_41),
new Alias(LocalData.S_Corpus_routes_68,LocalData.S_Corpus_forms_42),
new Alias(LocalData.S_Corpus_routes_75,LocalData.S_Corpus_forms_43),
new Alias(LocalData.S_Corpus_routes_79,LocalData.S_Corpus_forms_44),
new Alias(LocalData.S_Corpus_routes_47,LocalData.S_Corpus_forms_45),
new Alias(LocalData.S_Corpus_routes_252,LocalData.S_Corpus_forms_46),
new Alias(LocalData.S_Corpus_routes_252,LocalData.S_Corpus_forms_47),
    };
    static readonly Tip[] tips={
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_tips_2,LocalData.S_Corpus_tips_3,LocalData.S_Corpus_tips_4,LocalData.S_Corpus_tips_5,LocalData.S_Corpus_tips_6,LocalData.S_Corpus_tips_7,LocalData.S_Corpus_tips_8},LocalData.S_Corpus_tips_9),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_tips_10,LocalData.S_Corpus_tips_11},LocalData.S_Corpus_tips_12),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_tips_13,LocalData.S_Corpus_tips_14,LocalData.S_Corpus_tips_15,LocalData.S_Corpus_tips_16,LocalData.S_Corpus_tips_17,LocalData.S_Corpus_tips_18},LocalData.S_Corpus_tips_19),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_tips_20,LocalData.S_Corpus_tips_21,LocalData.S_Corpus_tips_22,LocalData.S_Corpus_tips_23,LocalData.S_Corpus_tips_24},LocalData.S_Corpus_tips_25),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_routes_149,LocalData.S_Corpus_tips_26,LocalData.S_Corpus_tips_27,LocalData.S_Corpus_tips_28,LocalData.S_Corpus_tips_29},LocalData.S_Corpus_tips_30),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_tips_31,LocalData.S_Corpus_tips_32,LocalData.S_Corpus_tips_33,LocalData.S_Corpus_tips_34},LocalData.S_Corpus_tips_35),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_routes_211,LocalData.S_Corpus_routes_212,LocalData.S_Corpus_tips_36},LocalData.S_Corpus_tips_37),
new Tip(LocalData.S_Corpus_tips_1,new string[]{LocalData.S_Corpus_tips_38,LocalData.S_Corpus_tips_39,LocalData.S_Corpus_tips_40,LocalData.S_Corpus_tips_41,LocalData.S_Corpus_tips_42},LocalData.S_Corpus_tips_43),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_45},LocalData.S_Corpus_tips_46),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_47,LocalData.S_Corpus_tips_48,LocalData.S_Corpus_tips_49,LocalData.S_Corpus_tips_50},LocalData.S_Corpus_tips_51),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_52,LocalData.S_Corpus_tips_53,LocalData.S_Corpus_tips_54,LocalData.S_Corpus_tips_55,LocalData.S_Corpus_tips_56,LocalData.S_Corpus_tips_57},LocalData.S_Corpus_tips_58),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_59,LocalData.S_Corpus_tips_60},LocalData.S_Corpus_tips_61),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_62,LocalData.S_Corpus_tips_63,LocalData.S_Corpus_tips_64},LocalData.S_Corpus_tips_65),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_66,LocalData.S_Corpus_tips_67,LocalData.S_Corpus_tips_68,LocalData.S_Corpus_tips_69},LocalData.S_Corpus_tips_70),
new Tip(LocalData.S_Corpus_tips_44,new string[]{LocalData.S_Corpus_tips_71},LocalData.S_Corpus_tips_72),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_routes_101,LocalData.S_Corpus_routes_102,LocalData.S_Corpus_routes_103,LocalData.S_Corpus_routes_62,LocalData.S_Corpus_routes_61,LocalData.S_Corpus_tips_74},LocalData.S_Corpus_tips_75),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_routes_180,LocalData.S_Corpus_tips_76,LocalData.S_Corpus_tips_77,LocalData.S_Corpus_tips_78},LocalData.S_Corpus_tips_79),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_tips_80,LocalData.S_Corpus_tips_81,LocalData.S_Corpus_tips_82,LocalData.S_Corpus_routes_182},LocalData.S_Corpus_tips_83),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_tips_84,LocalData.S_Corpus_routes_185},LocalData.S_Corpus_tips_85),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_routes_88,LocalData.S_Corpus_tips_86,LocalData.S_Corpus_tips_87},LocalData.S_Corpus_tips_88),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_routes_169,LocalData.S_Corpus_routes_170,LocalData.S_Corpus_routes_171,LocalData.S_Corpus_routes_172,LocalData.S_Corpus_tips_89,LocalData.S_Corpus_tips_90},LocalData.S_Corpus_tips_91),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_tips_92,"ios","win10",LocalData.S_Corpus_tips_93,LocalData.S_Corpus_tips_94,LocalData.S_Corpus_routes_4},LocalData.S_Corpus_tips_95),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_routes_94,LocalData.S_Corpus_routes_95,LocalData.S_Corpus_tips_96,LocalData.S_Corpus_tips_97},LocalData.S_Corpus_tips_98),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_routes_140,LocalData.S_Corpus_tips_99,LocalData.S_Corpus_tips_100,LocalData.S_Corpus_tips_101},LocalData.S_Corpus_tips_102),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_tips_103,LocalData.S_Corpus_tips_104,LocalData.S_Corpus_tips_105,LocalData.S_Corpus_routes_69,LocalData.S_Corpus_routes_70},LocalData.S_Corpus_tips_106),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_tips_107,LocalData.S_Corpus_tips_108,LocalData.S_Corpus_tips_109,LocalData.S_Corpus_tips_110,LocalData.S_Corpus_tips_111,LocalData.S_Corpus_tips_112,LocalData.S_Corpus_tips_113},LocalData.S_Corpus_tips_114),
new Tip(LocalData.S_Corpus_tips_73,new string[]{LocalData.S_Corpus_tips_115,LocalData.S_Corpus_tips_116,LocalData.S_Corpus_tips_117,LocalData.S_Corpus_tips_118},LocalData.S_Corpus_tips_119),
    };
    public static void Bind(Book b){
        for(int i=0;i<b.questions.Count;i++){
            string id=Source(b,i);
            if(b.current.ContainsKey(id))b.current[id]=-1;else b.current[id]=i;
        }
    }
    public static int Exact(Book b,string q){
        if(!b.useCorpus)return -1;
        string k=Book.Key(q);int i;
        foreach(var a in forms)if(Book.Key(a.word)==k&&b.current.TryGetValue(a.id,out i))return i;
        return -1;
    }
    public static HashSet<int> Hints(Book b,string q){
        var r=new HashSet<int>();if(!b.useCorpus)return r;
        foreach(var h in routes)if(h.keys.Any(k=>q.Contains(k)))
            foreach(string id in h.ids){int i;if(b.current.TryGetValue(id,out i)&&i>=0)r.Add(i);}
        return r;
    }
    public static string ExperienceKey(string question){
        string q=Book.Key(question);
        var chosen=tips.Where(t=>t.category==LocalData.S_Corpus_tips_1&&t.keys.Any(k=>q.Contains(k)))
            .OrderByDescending(t=>t.keys.Where(k=>q.Contains(k)).Max(k=>k.Length)).FirstOrDefault();
        return chosen==null?"":chosen.keys[0];
    }
    public static string Guide(Book b,string question){
        string prefix=LocalData.S_Corpus_Guide_1;
        if(!b.useCorpus)return prefix;
        string q=Book.Key(question);
        var matched=tips.Where(t=>t.keys.Any(k=>q.Contains(k))).GroupBy(t=>t.category)
            .Select(group=>group.OrderByDescending(t=>t.keys.Where(k=>q.Contains(k)).Max(k=>k.Length)).First())
            .Select(t=>t.category+LocalData.S_Corpus_Guide_2+t.text);
        return prefix+String.Join("\n",matched);
    }
    public static string Describe(Book b){
        return LocalData.S_Corpus_Describe_1+routes.Length+LocalData.S_Corpus_Describe_2+forms.Count(a=>Exact(b,a.word)>=0)+" / "+forms.Length+LocalData.S_Corpus_Describe_3+tips.Length+LocalData.S_Corpus_Describe_4+
          (b.baseline?LocalData.S_Corpus_Describe_5:LocalData.S_Corpus_Describe_6)+"\r\n";
    }
}
