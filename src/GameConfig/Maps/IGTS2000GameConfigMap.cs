// GameConfig map for IGTS2000.
// Key set derived from the only "System IGTS2000" .gam in the archive
// (Double_Diamond_Haywire_(IGT)_[Dx01].gam):
//   System, DIP 1, DIP 2, SetPercent, TotalIn, TotalOut, Effects, Played,
//   Game, Layout, ROM, SLAVEROM  (plus REEL 1..3, which repeat the same key
//   with different indices and are left unmodelled rather than flattened).

namespace MfmeFmlDecoder.GameConfig.Maps
{
    using MfmeFmlDecoder.GameConfig;

    internal static class IGTS2000GameConfigMap
    {
        public const string SystemName = "IGTS2000";

        private const string Json =
            @"{
              ""system"": ""IGTS2000"",
              ""controls"": {
                ""Caption"": {
                  ""kind"": ""text"",
                  ""storage"": ""fml"",
                  ""tag"": ""0x0C"",
                  ""encoding"": ""ascii-null-padded"",
                  ""readOnly"": true,
                  ""note"": ""Game Details Caption is read-only; mirrors layout Description tag 0x0C.""
                },
                ""DIP"": {
                  ""kind"": ""dip-banks"",
                  ""storage"": ""gam"",
                  ""banks"": {
                    ""DIP1"": {
                      ""gamLine"": ""DIP 1"",
                      ""bits"": 8
                    },
                    ""DIP2"": {
                      ""gamLine"": ""DIP 2"",
                      ""bits"": 8
                    }
                  },
                  ""stringLayout"": {
                    ""order"": ""unknown"",
                    ""index0"": ""UI switch 1"",
                    ""index7"": ""UI switch 8"",
                    ""on"": ""1"",
                    ""off"": ""0""
                  }
                },
                ""SetPercent"": {
                  ""kind"": ""number"",
                  ""storage"": ""gam"",
                  ""encoding"": ""integer"",
                  ""gamLine"": ""SetPercent <value>""
                },
                ""TotalIn"": {
                  ""kind"": ""number"",
                  ""storage"": ""gam"",
                  ""encoding"": ""integer"",
                  ""gamLine"": ""TotalIn <value>""
                },
                ""TotalOut"": {
                  ""kind"": ""number"",
                  ""storage"": ""gam"",
                  ""encoding"": ""integer"",
                  ""gamLine"": ""TotalOut <value>""
                },
                ""Effects"": {
                  ""kind"": ""number"",
                  ""storage"": ""gam"",
                  ""encoding"": ""integer"",
                  ""gamLine"": ""Effects <value>""
                },
                ""Played"": {
                  ""kind"": ""number"",
                  ""storage"": ""gam"",
                  ""encoding"": ""integer"",
                  ""gamLine"": ""Played <value>""
                },
                ""Game"": {
                  ""kind"": ""text"",
                  ""storage"": ""gam"",
                  ""encoding"": ""gam-line"",
                  ""gamLine"": ""Game <text>""
                },
                ""Layout"": {
                  ""kind"": ""text"",
                  ""storage"": ""gam"",
                  ""encoding"": ""gam-line"",
                  ""gamLine"": ""Layout <text>""
                },
                ""ROM"": {
                  ""kind"": ""text"",
                  ""storage"": ""gam"",
                  ""encoding"": ""gam-line"",
                  ""gamLine"": ""ROM <text>""
                },
                ""SLAVEROM"": {
                  ""kind"": ""text"",
                  ""storage"": ""gam"",
                  ""encoding"": ""gam-line"",
                  ""gamLine"": ""SLAVEROM <text>""
                }
              }
            }";

        public static GameConfigMap Create() =>
            GameConfigMap.FromJson(SystemName, "embedded:" + SystemName, Json);
    }
}
