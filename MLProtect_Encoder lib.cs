//---------------------------------------------------------------------------
// MLProtect_Encoderlib.cs : Personal protection code for the Medialooks License system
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
// 3. Call EncoderlibLic.IntializeProtection() method before creating any Medialooks 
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

    public class EncoderlibLic
    {        
        private static MLPROXYLib.CoMLProxyClass m_objMLProxy;
        private static string strLicInfo = @"[MediaLooks]
License.ProductName=Encoder lib
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={90534BE6-BA07-4751-BCF6-DCC53F1A9F4A}
License.Key={EC48EA7B-C0AD-8D25-0E76-56E1EC82FAEF}
License.Name=MRenderer Module
License.UpdateExpirationDate=December 13, 2023
License.Edition=MWriter
License.AllowedModule=*.*
License.Signature=742FF5BE7582EDD5B6EF0B0A9D291E4F9ADEF03B8FFEE51619C7EB55ED9C1CBCEB68C9F4F66BFD6EC0441939A6E0EE51D3BB80D406CA3E66B682B5D1131E37F306F825C095277A46F6F97B7673B51A609A9FF5E1F64E0087FB684F165AD4DB6B807D2C0B7F63AEE3EC2FBD235057827DC540E1B3C979FCDF3DB01BC75D7CE7AA

[MediaLooks]
License.ProductName=Encoder lib
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={6BC5FB77-DC2E-4F91-95C8-6ACCD2371EC2}
License.Key={5181ACD1-75A3-894C-E00C-B2A2E2EF0DEB}
License.Name=MWriter Module
License.UpdateExpirationDate=December 13, 2023
License.Edition=MWriter
License.AllowedModule=*.*
License.Signature=6739303F5F7B5A82CFC0D1A78DF3488B7C5397119BC9DCAB2C1EE417EFE1E3B8C1D2BB9CE77B0EBFA49E4BC496773127FB77DF26E1960B310E09A00DC80CA52446CD2CF196E0E13966EA89AFC9E798EA63B1019FE5E0BABBE4D43B1F10962170550FBCABF53ABF630C5D207809EB976EAE6302D63EBF6AAA5836316EFBF5030A

[MediaLooks]
License.ProductName=Encoder lib
License.IssuedTo=Exelient LLP
License.CompanyID=13826
License.UUID={880EA293-6CF9-481A-AFE4-22D43489DDF6}
License.Key={6F973FBE-12BE-7DA0-9F70-2BC0DA98CB83}
License.Name=MWebRTC module
License.UpdateExpirationDate=December 13, 2023
License.Edition=Standard gpu_h264
License.AllowedModule=*.*
License.Signature=AAB133601CDF0795F9B9833C17CD81ABDE9188608802C2C32C6FC7ACDFB29939082E00589425A1CA27792316C6851CE3AB60FAEF04F169CA40C41CECFD21C710334A28DD084262104D25920B2F59CFF4D35029234C0470F081990484AE7FF83C2D9AF7928AE4CEFA03F8E1BC0F1DA26E5145A57263EC5BF5A66789F621213A12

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