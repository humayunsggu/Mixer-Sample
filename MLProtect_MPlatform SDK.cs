//---------------------------------------------------------------------------
// MLProtect_MPlatformSDK.cs : Personal protection code for the Medialooks License system
//---------------------------------------------------------------------------
// Copyright (c) 2018, Medialooks Soft
// www.medialooks.com (dev@medialooks.com)
//
// Authors: Medialooks Team
// Version: 3.0.0.0
//
//---------------------------------------------------------------------------
// CONFIDENTIAL INFORMATION
//
// This file is Intellectual Property (IP) of Medialooks Soft and is
// strictly confidential. You can gain access to this file only if you
// sign a License Agreement and a Non-Disclosure Agreement (NDA) with
// Medialooks Soft. If you had not signed any of these documents, please
// contact <dev@medialooks.com> immediately.
//
//---------------------------------------------------------------------------
// Usage:
//
// 1. Add the reference to MLProxy.dll (located in the SDK /bin folder) in your C# project
//
// 2. Add this file to the project
//
// 3. Call MPlatformSDKLic.IntializeProtection() method before creating any Medialooks 
//    objects (for e.g. in Form_Load event handler)
//
// 4. Compile the project
//
// IMPORTANT: If you have several Medialooks products, don't forget to initialize
//            protection for all of them. For e.g.
//
//            MPlatformSDKLic.IntializeProtection();
//            DecoderlibLic.IntializeProtection();
//            etc.

using System;

    public class MPlatformSDKLic
    {        
        private static MLPROXYLib.CoMLProxyClass m_objMLProxy;
        private static string strLicInfo = @"[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={8E4CDCC2-F777-4BC4-8EA6-ABC5FC0310E8}
License.Key={129E46C7-01F9-4539-6989-AB6F296232E8}
License.Name=MPlaylist Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=90F238ED4D26F221F18D78D85083D1F38000DFDC25C525B0DCA41A74004361B27D107E6B88BA8C3066D0F12BCDC6861755538D47102CEE6A0FE371423001E7B6586D4E422F22BAF93091CE7DCFF5F8B50A35D539033B33A8D03D0FBDA4A5D4E57832C01D37B14CA49568D0FA0BB5216B3A1CAC887182CA647D880B1AEDC3C048

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={E48962F5-2028-4CB2-955E-8382B8883BB2}
License.Key={27CA65E8-1585-9F5D-9F7A-B2FBC36D4D82}
License.Name=MFile Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=A2171CABA812B77283A13805765E1833F75CA80306B6F3A05E34AA29B4827A48E0E7D04827CC3170A39F096D23B66F7050DED9B3374F6258E3F00F08F4936DB7267CD4039549171262CE87A4E3A171C588F202232A54D6B40E5949814E85FAB348BA15CF52B1D4CB3CE95001D9D1F24A7AD3A4E8611BF1F3B9C1EABEBEBFC9A9

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={2D159DB3-9C8E-4FCB-AAD9-5B39927CCE10}
License.Key={A032DA8B-02CB-A652-ADA7-5E0BD590D73A}
License.Name=MLive Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=8628E8E2F3BFBD75CF07EEAB3200690C5C2B2473CDC94F1A5981C83BEC17547B4CAF55CA5554346AD0D22AEB5578874552A401C6AA7383299511C093C153E86D46478CC7364C31C000326FD56DB4EA9D02FA92F49EC8242266C67FFD94CC0B1D188BA10B2F18BD0AC732B9893EF2FB4B29A9F16380FC8586DB13E3F31FB418C2

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={90534BE6-BA07-4751-BCF6-DCC53F1A9F4A}
License.Key={29C4D90B-7C83-8A4C-ACED-A867159F8451}
License.Name=MRenderer Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=CA7871AE9B1AC14199FB24D0E3D1E0BE5833DB6BCC2A4605BD6E20F9654D4DD5EF64F2BEE2FBB1498B255766B4BAFF535EAD2F96075507B91E8F369F1A7105655B9DC6E46C0793EF89E9D9026373D1992F33DFC11FA3F44C83C40745AFA937AF4038C6730A253A0079F660A90547C8486127BE0F9BD459D9AD10217FDFA8FC1A

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={0AF3BF71-97BA-48CC-9AE6-9CC299DE7AF1}
License.Key={E373E114-1F00-6608-0856-AB412768F33A}
License.Name=MTransportDS Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=FD07BAB65EEB62DEE93E154C94DA2DF0D8205D2F7E6753ACC4E042BB4604D487EC992A1B2322A62DC5A1F23F0F98CCC0BD90E78D23BDAA1F6626736677CAD757A525681F848395E2F4D1B0975EB2809DF8DA3B62E4CC2B96D2383CE31D20E90795F64EFDDAC27FAA1B60E32A64C960871970C68B9082CF77C98DA465AFCF1535

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={4A55AD8F-41F7-43CF-AE6C-1EB1B3F1DE8E}
License.Key={50A8AB8A-2783-D180-4417-639071CFAC99}
License.Name=MMixer Module (BETA)
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=944E14893E1867E7BE0529533D9BDF148897F8C09D9CB88CB6BA76AC7E8461EC1B55DF7C46B18FA9851822EFBFA6ACB4D31B412DDBABE83DC9EEC0E98FCF35620F2ABBC6BED4D06F5816D2DE4B1A22C317BEF3AE3D35E80B7C6EA43746ACEFFC690F72584E4809D15D491F7D28594C3E478CB06EAF50FB15DBB6021FDBF53EBD

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={FAEBEA99-EFC7-4244-B596-B0BC76009FFC}
License.Key={E9FFAC51-CEA3-D957-936F-83DC75B39D27}
License.Name=MediaLooks Character Generator
License.UpdateExpirationDate=May 27, 2023
License.Edition=Professional
License.AllowedModule=*.*
License.Signature=039462A33027F6B0824A7CCD0B1FD3646DE42FE0459DEE5400345B0931540BBD0C7334E9A4EF6D3E5EABDACF707EDE5DAF1A6343467F50364E5E5C61F4CAD9E533DFAA80E469B9A0A030B193E9B57EE77389753C0F10330726A2310E42163C1468CF2B79F4D5F7D4115054CA1DD87391E714A0D2E5F824A52BB09BD690EC962A

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={4E5EA1A8-8DD9-4D6F-BDB4-416476F7D48D}
License.Key={1E0D08BD-1F0C-2C18-5195-BC48287F63A7}
License.Name=MPlatform Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=81DD2179B8EFFA9C138F18F33E2FA7E8D04E908D814C43C28E14172FFF3A0593E34EC237134E68F70DF6543DB9106C366C7FA62D4F10B0F023207034E9456637C7292E1986EF0329D66E722ABB04B0BE134D7B86CFB95E4F57A625A36E4866AE6C72F774B7BCD78715104ED11630E680C61788BD792B5808FBD985505F0D55A8

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={ABF10D78-D5F7-4598-AC56-437D4382C23F}
License.Key={6B05E194-26BB-AFFE-B08E-E570698EECA0}
License.Name=Medialooks DXGI Screen Capture
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=5D634CB42DA97B09119A59D7829559FAFABD36E578FD2D57225946804114669650A3BB90E501703FEEC386B7CE33B4E4CA04663AFFF587E0A04958D821C1D7D06C9BC0A3714B2CB090901AC9F7D97A260672EF0142DDB369953AA28DB90BAEC8894DD36D9E45A1123EE40BBB5E65D57778F68C1EDBD71224314BB8690DDF625E

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={880EA293-6CF9-481A-AFE4-22D43489DDF6}
License.Key={9CC6BB7A-E2D0-39E4-885A-F6D61639C08D}
License.Name=MWebRTC module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=237BDB88E19B3C390F1F9A43FA914343390F7B9DCC19807120C3D3CA8BC76D4841D912BC3A29044B8ADB10E56CE099D370A34323E4F3CD880D481363F7F247D06672E988C07D6116D935BA9F7ECDFA69A15A8DA2987A5C782A7D57E8F72DB278805E62E16FF2FFB886D5F23387731E467CA1DC9AC7151FEB745464762E8C70B0

[MediaLooks]
License.ProductName=MPlatform SDK
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={F4092699-4034-4FA7-8480-DE7C1CE47974}
License.Key={E9FFAC51-9C57-24B2-63B3-C1CA36E63F0D}
License.Name=Delay internal module
License.UpdateExpirationDate=May 27, 2023
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=EC6740DC90C91EB4C9EE10B67288B0AE52FE665B8C51B6F64C5DB1F1D8902A989952840E437D36A8CB065D4E4B4470FE65356D3B4DCA1F763F3FFB01B1BC982C0498125F456B3D0DB51B62E5A4E60C3D0116B65D26AA60DAFF4C1DC1C9815E8D8607E03E9B8CAD71A078FB43F114E4A2E7DA209E02ACC44F7231BA603063BF15

";

		//License initialization
        public static void IntializeProtection()
        {
            if (m_objMLProxy == null)
            {
                // Create MLProxy object 
                m_objMLProxy = new MLPROXYLib.CoMLProxyClass();
                m_objMLProxy.PutString(strLicInfo);                
            }
           UpdatePersonalProtection();
        }

        private static void UpdatePersonalProtection()
        {
            ////////////////////////////////////////////////////////////////////////
            // MediaLooks License secret key
            // Issued to: Exelient LLP
            const long _Q1_ = 38912821;
            const long _P1_ = 39006217;
            const long _Q2_ = 47386303;
            const long _P2_ = 42228679;

            try
            {

                int nFirst = 0;
                int nSecond = 0;
                m_objMLProxy.GetData(out nFirst, out  nSecond);

                // Calculate First * Q1 mod P1
                long llFirst = (long)nFirst * _Q1_ % _P1_;
                // Calculate Second * Q2 mod P2
                long llSecond = (long)nSecond * _Q2_ % _P2_;

                uint uRes = SummBits((uint)(llFirst + llSecond));

                // Calculate check value
                long llCheck = (long)(nFirst - 29) * (nFirst - 23) % nSecond;
                // Calculate return value
                int nRand = new Random().Next(0x7FFF);
                int nValue = (int)llCheck + (int)nRand * (uRes > 0 ? 1 : -1);

                m_objMLProxy.SetData(nFirst, nSecond, (int)llCheck, nValue);

            }
            catch (System.Exception) { }

        }

        private static uint SummBits(uint _nValue)
        {
            uint nRes = 0;
            while (_nValue > 0)
            {
                nRes += (_nValue & 1);
                _nValue >>= 1;
            }

            return nRes % 2;
        }
    }