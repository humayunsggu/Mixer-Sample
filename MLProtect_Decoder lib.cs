//---------------------------------------------------------------------------
// MLProtect_Decoderlib.cs : Personal protection code for the Medialooks License system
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
// 3. Call DecoderlibLic.IntializeProtection() method before creating any Medialooks 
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

    public class DecoderlibLic
    {        
        private static MLPROXYLib.CoMLProxyClass m_objMLProxy;
        private static string strLicInfo = @"[MediaLooks]
License.ProductName=Decoder lib
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={8E4CDCC2-F777-4BC4-8EA6-ABC5FC0310E8}
License.Key={AAD44647-2715-FD45-E313-4A3CA0F5A0CE}
License.Name=MPlaylist Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=MDecoders
License.AllowedModule=*.*
License.Signature=7A569896E987B4A47C98A8D6C13D013D6E0EE88FD30DC82716D9BA20653FF5DE9E2EDC86A6D34909619061C84F1A089763D1B3061B59517BCC39A25479FE0D3A9CC40EAA4E0AFDE78350AB3C0CF181AA94E2B9BDA73DDD1DD5A71C774BFEE39D1A642924BC0F065F9C5C52D1934B2736680CC5B1C2D1AD11037167F35B99A05C

[MediaLooks]
License.ProductName=Decoder lib
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={E48962F5-2028-4CB2-955E-8382B8883BB2}
License.Key={3AA7A3F2-D222-5B7E-6853-911248B49464}
License.Name=MFile Module
License.UpdateExpirationDate=May 27, 2023
License.Edition=MDecoders
License.AllowedModule=*.*
License.Signature=B39E72F93C5C917DB37028797C5D485A5994E59402EC791049331446A15DB3FF97630C2A25F8D4A9DEFDECC67E4F708F4122F0A93688D104157BDE5081C27B05B3DF150423F56C0FFC8F39D8FC35E2B5B9935E2AA98FB5EA8BF1292EF7EDA11CF5670880BBD77BFD1F3387E0E2E8B76D50FFD36D1F3954CDAD591CFB941E4308

[MediaLooks]
License.ProductName=Decoder lib
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={4A55AD8F-41F7-43CF-AE6C-1EB1B3F1DE8E}
License.Key={5181ACD1-8006-2632-753A-98587346F137}
License.Name=MMixer Module (BETA)
License.UpdateExpirationDate=May 27, 2023
License.Edition=MDecoders
License.AllowedModule=*.*
License.Signature=35A4CCABDE76CB35ED3BD517B5E209A4CDFB039D79998C47AE5043817FB837EE4363F7E4C803FB6768F3DBEBF74B9EBB527604B8D17D6649D2397190CDADBDD0DF80A1A903EBB176ADCFFA867808C7AF643441365AA933380387D9C88B9D537F6649A903528867CC05205A1401AC29F3EC0F14ED7033148D935DB0DCCA7B4980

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