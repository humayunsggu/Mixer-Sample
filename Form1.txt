using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MPLATFORMLib;
using MControls;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MCHROMAKEYLib;
using exMixer.Properties;
using IMProps = MPLATFORMLib.IMProps;
using System.Threading;
using System.IO;
using System.Xml.Linq;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using static System.Net.WebRequestMethods;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using exCB;
using System.Runtime.InteropServices.ComTypes;


namespace exMixer
{
    public partial class Form1 : Form
    {
        MCCDisplayClass m_CCDisplay;
        MMixerClass m_objMixer;
        MMixerClass m_objMixerPGM;
        CancellationTokenSource m_cancellationTokenSource;
        MRendererClass m_objRenderer = new MRendererClass();
        string strName;
        private DateTime startTime;

        private string userSetTime;
        double dblFileDuration = 0;

        double outDuration;
        MLiveClass m_objLive;

        // New fields for NDI renderer and master mixer
        private MRendererClass m_ndiRenderer;
        private MMixerClass m_masterMixer;
        private bool isNdiRendererStarted = false;
        private string mixerStreamId;
        private string mixerPGMStreamId;

        public Form1()
        {
            InitializeComponent();
            //InitializeNDIRendererAndMixer();
            MPlatformSDKLic.IntializeProtection();
            DecoderlibLic.IntializeProtection();
            EncoderlibLic.IntializeProtection();
            ChromaKeypluginLic.IntializeProtection();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text += " - MPlatform SDK " + CheckVersionClass.GetVersion();
            }
            catch { }

            try
            {
                m_objMixer = new MMixerClass();
                m_objMixer.ObjectNameSet("exMixer");
                m_objMixerPGM = new MMixerClass();
                m_objMixerPGM.ObjectNameSet("exMixerPGM");
                m_objLive=new MLiveClass();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Can't create a MPlatform's object: " + exception.ToString(), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            m_cancellationTokenSource = new CancellationTokenSource();

            mPersistControl1.SetControlledObject(m_objMixer);
            mMixerList1.SetControlledObject(m_objMixer);
            mPreviewControlMixer1.SetControlledObject(m_objMixer);
            mFileSeeking1.SetControlledObject(m_objMixer);
            mFileState1.SetControlledObject(m_objMixer);
            mFormatControl1.SetControlledObject(m_objMixer);
            mRenderersList1.SetSourceObject(m_objMixerPGM);
            mMixerBackground1.SetControlledObject(m_objMixer);
            mAudioMeter1.SetControlledObject(m_objMixerPGM);
            mAudioMeter2.SetControlledObject(m_objMixer);
            // mAudioMeter1.SizeChanged += new EventHandler(mAudioMeter1_SizeChanged);
            mElementsTree1.SetControlledObject(m_objMixer);
            mScenesCombo1.SetControlledObject(m_objMixer);
            mScenesCombo1.OnActiveSceneChange += new EventHandler(mScenesCombo1_OnActiveSceneChange);
            mMixerList1.OnMixerSelChanged += new EventHandler(mMixerList1_OnMixerSelChanged);
            mPersistControl1.OnLoad += new EventHandler(mPersistControl1_OnLoad);
            mAttributesList1.ElementDescriptors = MHelpers.MMixerElementDescriptors;
            mPreviewControlMixer1.OnElementClick += new EventHandler(mPreviewControlMixer1_OnElementClick);
            m_objMixer.ObjectStart(null);
            mFormatControl1.UpdateFormats_2ch();

            mElementsTree2.SetControlledObject(m_objMixerPGM);
            mScenesCombo2.SetControlledObject(m_objMixerPGM);
            mScenesCombo2.OnActiveSceneChange += new EventHandler(mScenesCombo2_OnActiveSceneChange);
            //mRenderersList1.SetSourceObject(m_objMixerPGM);
            CreateDynamicButton();
            startTime = DateTime.Now;
            // m_ndiRenderer = new MRendererClass();
            //mRenderersList1.SetSourceObject(m_objMixerPGM);

            m_masterMixer = new MMixerClass();
            m_masterMixer.ObjectStart(null);
           
        }

        // WARNING! Need for release all OnEvent/OnFrame objects!
        private void timerReleaseEvents_Tick(object sender, EventArgs e)
        {
            GC.Collect();
        }

        void mPreviewControlMixer1_OnElementClick(object sender, EventArgs e)
        {
            try
            {
                mElementsTree1.SelectedElement = (MElement)sender;
            }
            catch (System.Exception) { }
        }

        void mAudioMeter1_SizeChanged(object sender, EventArgs e)
        {
            //panelMixer.Width = panelScenes.Left - mAudioMeter1.Width - 16;
           // mAudioMeter1.Location = new Point(panelScenes.Left - mAudioMeter1.Width - 8, mAudioMeter1.Top);

        }

        void mScenesCombo1_OnActiveSceneChange(object sender, EventArgs e)
        {
            mElementsTree1.UpdateTree(false);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            m_cancellationTokenSource.Cancel();
            mMixerList1.SetControlledObject(null);
            if (m_objMixer != null)
            {
                m_objMixer.ObjectClose();
                Marshal.ReleaseComObject(m_objMixer);
            }
            
            if (m_objMixerPGM != null)
            {
                m_objMixerPGM.ObjectClose();
                Marshal.ReleaseComObject(m_objMixerPGM);
            }
                
            if (m_objLive != null)
            {
                m_objLive.ObjectClose();
                Marshal.ReleaseComObject(m_objLive);
            }
                
            if (m_objRenderer != null)
            {
                m_objRenderer.ObjectClose();
                Marshal.ReleaseComObject(m_objRenderer);
            }
                
        }

        void mPersistControl1_OnLoad(object sender, EventArgs e)
        {
            mMixerList1.UpdateList(true);
            mElementsTree1.UpdateTree(true);
            mScenesCombo1.UpdateCombo();

            try
            {
                flowLayoutPanel1.Controls.Clear();
                for (int i = 0; i < mScenesCombo1.Items.Count; i++)
                {
                    CreateDynamicButton(i);
                }
              //  m_objMixer.FilePlayStop(0);
               // mMixerList1.btnPlayLive.PerformClick();


            }
            catch (System.Exception) { }
        }

        //////////////////////////////////////////////////////////////////////////
        // For update seeking control (all files / selected file)

        void mMixerList1_OnMixerSelChanged(object sender, EventArgs e)
        {
            ListView listView = (ListView)sender;
            if (listView.SelectedItems.Count > 0)
            {
                mFileSeeking1.Enabled = true;
                mFileSeeking1.SetControlledObject(listView.SelectedItems[0].Tag);

                mFileState1.Enabled = true;
                mFileState1.SetControlledObject(listView.SelectedItems[0].Tag);

                buttonAddCurrent.Enabled = (mElementsTree1.SelectedElement != null);

                MCHROMAKEYLib.MChromaKey2 objChromaKey = GetChromakeyFilter(listView.SelectedItems[0].Tag);
                ListView.SelectedListViewItemCollection coll = listView.SelectedItems;
                checkBoxCK.CheckedChanged -= new System.EventHandler(this.checkBoxCK_CheckedChanged);
                checkBoxCK.Checked = objChromaKey == null ? false : true;
                checkBoxCK.CheckedChanged += new System.EventHandler(this.checkBoxCK_CheckedChanged);

                buttonChromaProps.Enabled = checkBoxCK.Checked;
            }
            else
            {
                mFileSeeking1.Enabled = true;
                mFileSeeking1.SetControlledObject(m_objMixer);

                buttonAddCurrent.Enabled = false;
                checkBoxCK.Checked = false; ;
                buttonChromaProps.Enabled = false;

                mFileState1.Enabled = true;
                mFileState1.SetControlledObject(m_objMixer);
            }


        }

        //////////////////////////////////////////////////////////////////////////
        // Elements tree code

        private void mElementsTree1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                MElement pElement = (MElement)e.Node.Tag;
                mAttributesList1.SetControlledObject(pElement);

                buttonAddCurrent.Enabled = (mElementsTree1.SelectedElement != null) && (mMixerList1.SelectedItem != null);
                buttonAddVideo.Enabled = (mElementsTree1.SelectedElement != null);
                buttonRemove.Enabled = (mElementsTree1.SelectedElement != null);

                mElementsTree1.SelectedElement.AttributesStringGet("stream_id", out string sStreamID);
                              
                
                foreach (ListViewItem item in mMixerList1.listViewFiles.Items)
                {
                    if (item.SubItems[0].Text == sStreamID)
                    {
                        item.Selected = true;
                    }
                }


            }
            catch (System.Exception) { }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            MElement pRemove = mElementsTree1.SelectedElement;
            if (pRemove != null)
            {
                pRemove.ElementDetach((double)numericTimeForChange.Value);
                mElementsTree1.UpdateTree(false);
            }
        }

        private void buttonAddVideo_Click(object sender, EventArgs e)
        {
            MElement pRoot = mElementsTree1.SelectedElement;
            if (pRoot != null)
            {
                MElement pChild;
                ((IMElements)pRoot).ElementsAdd("", "video", "stream_idx=0 h=0.5 w=0.5 show=1", out pChild, (double)numericTimeForChange.Value);
                mElementsTree1.UpdateTree(true);
                mElementsTree1.SelectedElement = pChild;
            }
        }

        private void buttonAddCurrent_Click(object sender, EventArgs e)
        {
            // Get selected stream id
            string sStreamID;
            ((IMProps)mMixerList1.SelectedItem).PropsGet("stream_id", out sStreamID);

            MElement pRoot = mElementsTree1.SelectedElement;
            if (pRoot != null)
            {
                MElement pChild;
                ((IMElements)pRoot).ElementsAdd("", "video", "stream_id=" + sStreamID + " h=1 w=1 show=1", out pChild, (double)numericTimeForChange.Value);
                mElementsTree1.UpdateTree(true);
                mElementsTree1.SelectedElement = pChild;
            }


        }

        private void numericTimeForChange_ValueChanged(object sender, EventArgs e)
        {
            mElementsTree1.TimeForChange = (double)numericTimeForChange.Value;
            mAttributesList1.TimeForChange = (double)numericTimeForChange.Value;
        }

        //////////////////////////////////////////////////////////////////////////
        // Active scene selection

        private void buttonSceneAdd_Click(object sender, EventArgs e)
        {
            IMElements pNewScene;
            string strName = "mixer_scene";
            m_objMixer.ScenesAdd("", ref strName, out pNewScene);
            mScenesCombo1.UpdateCombo();
        }

        private void buttonSceneAddCopy_Click(object sender, EventArgs e)
        {
            IMElements pNewScene;
            string strName = "mixer_scene";
            m_objMixer.ScenesAdd("copy_active='true'", ref strName, out pNewScene);
            mScenesCombo1.UpdateCombo();
        }

        private void buttonSceneRemove_Click(object sender, EventArgs e)
        {
            if (mScenesCombo1.SelectedIndex >= 0)
            {
                try
                {
                    m_objMixer.ScenesRemove(mScenesCombo1.SelectedItem.ToString());
                }
                catch (System.Exception) { }
                mScenesCombo1.UpdateCombo();
            }
        }

        //////////////////////////////////////////////////////////////////////////
        // CG 

        //string m_strItemID;
        public MLCHARGENLib.CoMLCharGen m_objCharGen;
        private void checkBoxCG_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCG.Checked)
            {
                m_objCharGen = new MLCHARGENLib.CoMLCharGen();
                m_objMixer.PluginsAdd(m_objCharGen, 0);

                //m_objCharGen.AddNewItem("MediaLooks", 0.1, 0.1, 1, 1, ref m_strItemID);
                //m_objCharGen.SetItemProperties(m_strItemID, "movement::speed-x", "1", "", 0);
                //m_objCharGen.ShowItem(m_strItemID, 1, 1000);

                CgEditorButton.Enabled = true;
                buttonCG_Props.Enabled = true;
            }
            else
            {
                //try
                //{
                //    m_objCharGen.RemoveItem(m_strItemID, 1000);
                //}
                //catch (System.Exception ex){}

                //m_strItemID = "";
                m_objMixer.PluginsRemove(m_objCharGen);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(m_objCharGen);
                m_objCharGen = null;

                CgEditorButton.Enabled = false;
                buttonCG_Props.Enabled = false;
            }
        }

        private void buttonCG_Props_Click(object sender, EventArgs e)
        {
            if (m_objCharGen == null)
            {
                m_objCharGen = new MLCHARGENLib.CoMLCharGen();
                m_objMixer.PluginsAdd(m_objCharGen, 0);
            }

            m_objCharGen.ShowPropertiesPage(Handle.ToInt32());
        }

        //////////////////////////////////////////////////////////////////////////
        // Virtual sources

        private void checkBoxVSource_CheckedChanged(object sender, EventArgs e)
        {
            m_objMixer.ObjectVirtualSourceCreate(checkBoxVSource.Checked ? 1 : 0, "", "");
        }

        private void checkBoxCK_CheckedChanged(object sender, EventArgs e)
        {
            if (mMixerList1.SelectedItem != null)
            {
                IMPlugins pPlugins = mMixerList1.SelectedItem as IMPlugins;
                int nCount;
                long nCBCookie;
                object pPlugin = null;
                bool isCK = false;
                pPlugins.PluginsGetCount(out nCount);
                for (int i = 0; i < nCount; i++)
                {
                    pPlugins.PluginsGetByIndex(i, out pPlugin, out nCBCookie);

                    if (pPlugin is IMChromaKey2)
                    {
                        isCK = true;
                        break;
                    }
                }

                if (checkBoxCK.Checked == true && isCK == false)
                {
                    pPlugins.PluginsAdd(new MCHROMAKEYLib.MChromaKey2(), 0);
                }
                else if (checkBoxCK.Checked == false && isCK == true)
                {
                    pPlugins.PluginsRemove(pPlugin);
                }
                buttonChromaProps.Enabled = checkBoxCK.Checked;
            }
        }

        private void buttonInitCK_Click(object sender, EventArgs e)
        {
            if (mMixerList1.SelectedItem != null)
            {
                MCHROMAKEYLib.MChromaKey2 objChromaKey = GetChromakeyFilter(mMixerList1.SelectedItem);
                if (objChromaKey != null)
                {
                    FormChromaKey formCK = new FormChromaKey(objChromaKey);

                    formCK.ShowDialog();
                }
            }
        }

        private MCHROMAKEYLib.MChromaKey2 GetChromakeyFilter(object source)
        {
            MCHROMAKEYLib.MChromaKey2 pChromaKey = null;
            try
            {
                int nCount = 0;
                IMPlugins pPlugins = (IMPlugins)source;
                pPlugins.PluginsGetCount(out nCount);
                for (int i = 0; i < nCount; i++)
                {
                    object pPlugin;
                    long nCBCookie;
                    pPlugins.PluginsGetByIndex(i, out pPlugin, out nCBCookie);
                    try
                    {
                        pChromaKey = (MCHROMAKEYLib.MChromaKey2)pPlugin;
                        break;
                    }
                    catch { }
                }
            }
            catch { }
            return pChromaKey;
        }

        private void mPreviewControlMixer1_SizeChanged(object sender, EventArgs e)
        {
            this.Refresh();
        }

        private void CgEditorButton_Click(object sender, EventArgs e)
        {
            CGEditor_WinForms.MainWindow cgEditor = new CGEditor_WinForms.MainWindow();
            cgEditor.SetSourceObject(m_objMixer, m_objCharGen);
            cgEditor.ShowDialog(this);
        }

        private void buttonStat_Click(object sender, EventArgs e)
        {
            StatWin sw = new StatWin(m_objMixer, "mixer", "MMixer", m_cancellationTokenSource.Token);
            sw.Show();
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (m_CCDisplay != null)
            {
                m_objMixer.PluginsRemove(m_CCDisplay);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(m_CCDisplay);
                m_CCDisplay = null;
            }

            if (checkBoxCC.Checked)
            {
                m_CCDisplay = new MCCDisplayClass();
                m_objMixer.PluginsAdd(m_CCDisplay, 0);
            }
        }
        private IMStreams m_pMixerStreams;
        private void button1_Click(object sender, EventArgs e)
        {


            try
            {
                // Initialize master mixer if not already initialized
                if (m_masterMixer == null)
                {
                    m_masterMixer = new MMixerClass();
                    m_masterMixer.ObjectStart(null);
                }

                // Clear existing streams to avoid duplicates
               // m_masterMixer.StreamsRemove(-1, ""); // Remove all streams

                // Add m_objMixer as a stream to the master mixer using mp://
                MItem streamMixerItem;
                m_masterMixer.StreamsAdd(mixerStreamId, null, "mp://exMixer", "show=1", out streamMixerItem, 0.0);
                streamMixerItem.FilePlayStart(); // Enable m_objMixer by default
                Console.WriteLine($"Added mp://exMixer to master mixer with ID: {mixerStreamId}");

                // Add m_objMixerPGM as a stream to the master mixer using mp://
                MItem streamPGMItem;
                m_masterMixer.StreamsAdd(mixerPGMStreamId, null, "mp://exMixerPGM", "show=0", out streamPGMItem, 0.0);
                streamPGMItem.FilePlayStart(); // Disable m_objMixerPGM by default
                Console.WriteLine($"Added mp://exMixerPGM to master mixer with ID: {mixerPGMStreamId}");

                // Configure master mixer scene
                IMElements masterScene;
                m_masterMixer.ScenesActiveGet(out string pgmSIDMaster, out int pgmSIndexMaster, out masterScene);

                // Find or create foreground element
                MElement foregroundElement = null;
                masterScene.ElementsGetCount(out int existingCount);
                for (int i = 0; i < existingCount; i++)
                {
                    masterScene.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        foregroundElement = element;
                        break;
                    }
                }

                if (foregroundElement == null)
                {
                    masterScene.ElementsAdd("", "foreground", "", out foregroundElement, 0.0);
                }

                // Clear existing video elements to avoid duplicates
                //((IMElements)foregroundElement).ElementsRemove(-1, "");

                // Add video elements for each stream
                ((IMElements)foregroundElement).ElementsAdd("", "video", $"stream_id='{mixerStreamId}' h=1 w=1 show=1", out MElement mixerVideoElement, 0.0);
                ((IMElements)foregroundElement).ElementsAdd("", "video", $"stream_id='{mixerPGMStreamId}' h=1 w=1 show=0", out MElement pgmVideoElement, 0.0);

                // Set up preview in panel15
                m_masterMixer.PreviewWindowSet("", panel15.Handle.ToInt32());
                m_masterMixer.PreviewEnable("", 1, 1);
                m_masterMixer.ScenesActiveSet("scene_000", "");

                // Update format control (assuming this is necessary for your setup)
                mFormatControl1.UpdateFormats_2ch();

                // Initialize NDI renderer if not already initialized
                if (m_ndiRenderer == null)
                {
                    m_ndiRenderer = new MRendererClass();
                    m_ndiRenderer.DeviceSet("renderer", "NDI Renderer", "");
                    m_ndiRenderer.PropsSet("line-out", "Mixer_NDI_Output");
                    m_ndiRenderer.PropsSet("ndi_auto_connect", "0"); // Manual connection control
                    m_ndiRenderer.PropsSet("ndi_hwaccel", "1"); // Enable hardware acceleration
                    m_ndiRenderer.PropsSet("renderer_mode", "1"); // Use FrameStore mode
                    m_ndiRenderer.ObjectStart(m_masterMixer);
                    isNdiRendererStarted = true;
                    Console.WriteLine("NDI Renderer initialized with master mixer");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing NDI Renderer or Mixer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {

            m_objMixer.ScenesActiveGet(out string SID, out int SIndex, out IMElements SElements);
            SElements.ElementsGetCount(out int count);


            for (int i = 0; i < count; i++)
            {
                SElements.ElementsGetByIndex(i, out MElement childElement);
                childElement.ElementGet(out string eType, out string eXML);
                mMixerList1.SelectedItem.FileNameGet(out string fpath);

                if (eType == "foreground")
                {
                    MElement pRoot0 = mElementsTree2.SelectedElement;
                    if (pRoot0 != null)
                    {
                        string xmlString = eXML.ToString();
                        // Parse the XML string
                        XElement root = XElement.Parse(xmlString);
                        // Find the video element and get the stream_id attribute
                        string streamId = root.Element("video").Attribute("stream_id").Value;
                        Console.WriteLine(streamId); // Output: stream-002
                        MElement pChild0;

                        ((IMElements)pRoot0).ElementsAdd("", "video", "stream_id=" + streamId + " h=1 w=1 show=1", out pChild0, 0.0);
                        //m_objMixerPGM.StreamsAdd(streamId, null, "fileName", "", out MItem pFile1, 0.0);


                        //pChild0.ElementSet("video",eXML,0.0);

                        // childElement.AttributesClone(out IMAttributes childAttribClone);


                        mElementsTree2.UpdateTree(true);
                        mElementsTree2.SelectedElement = pChild0;

                        //  m_objMixer.StreamsAdd()
                    }
                }
            }



            //  string sStreamID;
            ////((IMProps)mMixerList1.SelectedItem).PropsGet("stream_id", out sStreamID);
            //  MElement pRoot = mElementsTree2.SelectedElement;
            //  if (pRoot != null)
            //  {
            //      MElement pChild;
            //      ((IMElements)pRoot).ElementsAdd("", "video", "stream_id=stream-000 h=0.5 w=0.5 show=1", out pChild, (double)numericTimeForChange.Value);
            //      ((IMElements)pRoot).ElementsAdd("", "video", "stream_id=stream-001 h=1 w=1 show=1", out pChild, (double)numericTimeForChange.Value);
            //      mElementsTree2.UpdateTree(true);
            //      mElementsTree2.SelectedElement = pChild;
            //  }
            //  string fileName = @"C:\Users\HS\Videos\BARAT.mp4";
            //  m_objMixerPGM.StreamsAdd("stream-000", null, fileName, "", out MItem pFile, 0.0);
            //  string fileName2 = @"C:\Users\HS\Videos\Claudia.mp4";
            //  m_objMixerPGM.StreamsAdd("stream-001", null, fileName2, "", out MItem pFile1, 0.0);

            // mElementsTree2.UpdateTree(true);
            //mElementsTree2.SelectedElement = pChild;

            m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
            m_objMixerPGM.PreviewEnable("", 1, 1);
            m_objMixerPGM.ObjectStart(null);
            mFormatControl1.UpdateFormats_2ch();
        }
        void mScenesCombo2_OnActiveSceneChange(object sender, EventArgs e)
        {
            mElementsTree2.UpdateTree(false);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            MLiveClass objLive = new MLiveClass();
            try
            {
                m_objMixer.ScenesActiveGet(out string SID, out int SIndex, out IMElements SElements);
                SElements.ElementsGetCount(out int Count);
                for (int i = 0; i < Count; i++)
                {
                    SElements.ElementsGetByIndex(i, out MElement childElement);
                    childElement.ElementGet(out string eType, out string eXML);
                    // mMixerList1.SelectedItem.FileNameGet(out string fpath);
                    //sourceElements.ElementsGetByIndex(i, out MElement element);
                    if (eType == "foreground")
                    {

                        MElement pRoot = mElementsTree2.SelectedElement;
                        if (pRoot != null)
                        {
                            string xmlString = eXML.ToString();
                            // Parse the XML string
                            XElement root = XElement.Parse(xmlString);
                            // Find the video element and get the stream_id attribute
                            string streamId = root.Element("video").Attribute("stream_id").Value;
                            string show = root.Element("video").Attribute("show").Value;
                            string h = root.Element("video").Attribute("h").Value;
                            string w = root.Element("video").Attribute("w").Value;
                            string pos = root.Element("video").Attribute("pos").Value;
                            string x = root.Element("video").Attribute("x").Value;
                            string y = root.Element("video").Attribute("y").Value;

                            ((IMElements)pRoot).ElementsAdd("", "video", "stream_id=" + streamId + " h=" + h + " w=" + w + " pos=" + pos + " show=" + show + " x=" + x + " y=" + y, out MElement pChild, 0.0);
                            m_objMixer.StreamsGetCount(out int streamCount);
                            for (int j = 0; j < streamCount; j++)
                            {
                                m_objMixer.StreamsGetByIndex(j, out string currentStreamId, out MItem streamItem);
                                if (currentStreamId == streamId && streamItem != null)
                                {
                                    streamItem.FileNameGet(out string filePath);
                                    if (filePath != "MLive")
                                    { m_objMixerPGM.StreamsAdd(streamId, null, filePath, "", out MItem pFile, 0.0); }
                                    else
                                    {
                                        m_objMixerPGM.StreamsAdd(streamId, objLive, "live_src", "", out MItem plive, 0.0);
                                    }
                                }
                            }
                        }
                    }

                    mElementsTree2.UpdateTree(true);
                    mScenesCombo2.UpdateCombo();
                    m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
                    m_objMixerPGM.PreviewEnable("", 1, 1);
                    m_objMixerPGM.ObjectStart(null);
                    mFormatControl1.UpdateFormats_2ch();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying scene to PGM: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button9_Click(object sender, EventArgs e)
        {
            //    
            Dictionary<string, string> streamIdLiveName0 = new Dictionary<string, string>(); // Map source streamId to its live source name 

            try
            {
                double pos = 0.0;
                string loopBool = "";
                MItem pgmItem;
                // Get the active scene from m_objMixer
                m_objMixer.ScenesActiveGet(out string sourceSID, out int sourceSIndex, out IMElements sourceElements);
                m_objMixer.StreamsBackgroundGet(out string BGPath, out MItem pBG);
                // Get the active scene from m_objMixerPGM (default scene)
                m_objMixerPGM.ScenesActiveGet(out string pgmSID, out int pgmSIndex, out IMElements pgmElements);

                // Get the foreground element in PGM's active scene (default exist)
                MElement pgmForegroundElement = null;
                if (mElementsTree2.SelectedElement != null)
                {
                    pgmForegroundElement = mElementsTree2.SelectedElement;
                }
                else
                {
                    pgmElements.ElementsGetCount(out int existingCount);
                    for (int i = 0; i < existingCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "foreground")
                        {
                            pgmForegroundElement = element;
                            break;
                        }
                    }
                }
                if (pgmForegroundElement == null)
                {
                    throw new Exception("PGM foreground element not found.");
                }
                // Automatically select the foreground node in mElementsTree2
                mElementsTree2.SelectedElement = pgmForegroundElement;
                // Find the foreground element in the source scene
                MElement sourceForegroundElement = null;
                sourceElements.ElementsGetCount(out int sourceCount);
                for (int i = 0; i < sourceCount; i++)
                {
                    sourceElements.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        sourceForegroundElement = element;
                        break;
                    }
                }

                // Dictionary to store streamID to file path or live source mappings
                Dictionary<string, (string filePath, bool isLive)> streamInfo = new Dictionary<string, (string, bool)>();

                // Recursively process all child and subchild elements under the source foreground
                if (sourceForegroundElement != null)
                {
                    void ProcessElements(IMElements parentElement, IMElements targetParent)
                    {
                        // count and remove existing elements

                        // Remove all existing elements under the target parent (PGM foreground)
                        ((IMElements)targetParent).ElementsGetCount(out int eCount);
                        for (int k = eCount - 1; k >= 0; k--)
                        {
                            ((IMElements)targetParent).ElementsGetByIndex(k, out MElement existingElement);
                            existingElement.ElementDetach(0.0);
                        }
                        mElementsTree2.UpdateTree(false);

                        parentElement.ElementsGetCount(out int childCount);
                        for (int i = 0; i < childCount; i++)
                        {
                            parentElement.ElementsGetByIndex(i, out MElement childElement);
                            childElement.ElementGet(out string eType, out string eXML);

                            try
                            {
                                // Add the element to the target parent (PGM foreground or its subchildren)
                                MElement newElement;
                                ((IMElements)targetParent).ElementsAdd("", eType, eXML, out newElement, 0.0);

                                //if (eType == "video")
                                //{

                                //string xmlString = eXML.ToString();
                                //// Parse the XML string
                                //XElement root = XElement.Parse(xmlString);
                                //// Find the video element and get the stream_id attribute
                                //string streamId = root.Element("video").Attribute("stream_id").Value;

                                string exml = eXML.ToString();
                                string streamId = Regex.Match(exml, @"stream_id='([^']*)'").Groups[1].Value;

                                if (!string.IsNullOrEmpty(streamId))
                                {
                                    // Collect stream information
                                    m_objMixer.StreamsGetCount(out int streamCount);
                                    for (int j = 0; j < streamCount; j++)
                                    {
                                        m_objMixer.StreamsGetByIndex(j, out string currentStreamId, out MItem streamItem);
                                        if (currentStreamId == streamId && streamItem != null)
                                        {
                                            streamItem.FilePosGet(out pos);
                                            ((IMProps)streamItem).PropsGet("loop", out loopBool);
                                            streamItem.FileNameGet(out string filePath);

                                            if (!string.IsNullOrEmpty(filePath) && !streamInfo.ContainsKey(streamId))
                                            {
                                                streamInfo.Add(streamId, (filePath, filePath.StartsWith("MLive")));
                                            }
                                            break;
                                        }
                                    }
                                }
                                //}

                                // Recursively process child elements
                                ((IMElements)childElement).ElementsGetCount(out int subChildCount);
                                if (subChildCount > 0)
                                {
                                    ProcessElements((IMElements)childElement, (IMElements)newElement);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing element {i}: {ex.Message}");
                            }
                        }
                    }

                    // Start processing from the source foreground to the PGM foreground
                    ProcessElements((IMElements)sourceForegroundElement, (IMElements)pgmForegroundElement);

                    // Add streams to m_objMixerPGM

                    foreach (var stream in streamInfo)
                    {
                        try
                        {
                            // Check if stream already exists in m_objMixerPGM
                            m_objMixerPGM.StreamsGetCount(out int pgmStreamCount);
                            Dictionary<string, string> streamIdMapping = new Dictionary<string, string>(); // Map source streamId to new PGM streamId
                            int liveSourceCounter = 1;
                            bool streamExists = false;
                            for (int j = 0; j < pgmStreamCount; j++)
                            {
                                m_objMixerPGM.StreamsGetByIndex(j, out string existingStreamId, out pgmItem);


                                if (existingStreamId.StartsWith("MLive"))
                                {
                                    string numberPart = existingStreamId.Replace("MLive", "");
                                    if (int.TryParse(numberPart, out int number))
                                    {
                                        liveSourceCounter = Math.Max(liveSourceCounter, number + 1);
                                    }
                                }

                                if (existingStreamId == stream.Key)
                                {
                                    //if you want any existing streams to be added again make streamexist false,
                                    //if set to true existing streams will no be added new position will also not updated
                                    streamExists = true;
                                    break;
                                }
                            }
                            if (!streamExists)
                            {
                                if (stream.Value.isLive)
                                {
                                    MLiveClass liveSource = new MLiveClass();
                                    //liveSource.DeviceSet(stream.Value.deviceType ?? "video", stream.Value.deviceName ?? "", stream.Value.deviceParam ?? "");
                                    //liveSource.ObjectStart(null);
                                    string mpSource = $"MLive{liveSourceCounter:D3}";
                                    streamIdMapping.Add(stream.Key, mpSource);
                                    foreach (var item in mMixerList1.streamIdLiveName)
                                    {
                                        if (stream.Key == item.Key)
                                        {
                                           
                                            
                                            streamIdLiveName0.Add(item.Key, item.Value);
                                            //m_objMixerPGM.StreamsAdd(item.Key, null, "mp://" + item.Value, "", out MItem pLive, 0.0);
                                            m_objMixerPGM.StreamsAdd(item.Key, null, "mp://" + item.Value, "live transition=fade duration=2.5", out MItem pLive, 2.0);
                                            // m_objMixerPGM.StreamsAdd(item.Key, mpSource, "live_src", "external_object='false'", out MItem pLive, 0.0);
                                           // m_objMixerPGM.StreamsAdd(item.Key, null, item.Value, "external_object='false'", out MItem pLive, 0.0);
                                           // ((IMProps)pLive).PropsSet("trans_pos", "0.5");

                                            m_objMixerPGM.StreamsBackgroundSet(null, BGPath, "fade", out MItem TItem, 2.0);
                                        }


                                    }
                                    //if (streamName=)

                                    //m_objMixerPGM.StreamsAdd(stream.Key, null, "", "live", out MItem plive, 0.0);

                                    // m_objMixerPGM.StreamsAdd(stream.Key, null, "live_src", "external_object='false'", out MItem pLive, 0.0);
                                    //if (liveSourceCounter > 1)
                                    //{
                                    //    m_objMixerPGM.StreamsAdd(, null, "mp://" + linkName, "", out MItem pLive, 0.0);
                                    //}
                                    //else { m_objMixerPGM.StreamsAdd(stream.Key, null, "mp://MLive", "", out MItem pLive, 0.0); }

                                    //liveSourceCounter++;
                                }
                                else
                                {

                                    string loopAttribute = loopBool == "true" ? "loop=true" : "";
                                    m_objMixerPGM.StreamsBackgroundSet(null, BGPath, "fade", out MItem TItem, 0.0);
                                    m_objMixerPGM.StreamsAdd(stream.Key, null, stream.Value.filePath, loopAttribute, out MItem pFile, 0.0);
                                    pFile.FilePosSet(pos, 1.0);

                                    // Set position on the newly added stream

                                    //     m_objMixerPGM.StreamsAdd(stream.Key, null, stream.Value.filePath, "loop=true", out MItem pFile, 0.0);

                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error adding stream {stream.Key}: {ex.Message}");
                        }
                    }
                }

                // Verify elements were added
                ((IMElements)pgmForegroundElement).ElementsGetCount(out int newChildCount);
                Console.WriteLine($"Number of child elements under PGM foreground: {newChildCount}");

                // Update PGM controls and preview
                mElementsTree2.UpdateTree(true);
                mScenesCombo2.UpdateCombo();
                m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
                m_objMixerPGM.PreviewEnable("", 0, 1);
                m_objMixerPGM.ObjectStart(null);
                mFormatControl1.UpdateFormats_2ch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying scene to PGM: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button10_Click(object sender, EventArgs e)
        {
            // KEY considerations

            //1. get active scene
            //2. GetHashCode all elements under active scenes forground node including child nodes
            //3. get all the streams from mixer stream list where streamids are matched with the elements stream ids
            //4. get all the attributes of all elements in master mixer object into xml string
            //5. create dictionary and add all data to it
            //6. check if any element already exist in mixerpgm and its element tree and remove them
            //7. now add the elements to pgm tree and add streams to mixerPGM

            // Now the problem is: need to keep track of file properties too (its current position in Master Mixer and its loop property too)
            // for that add them to dictionary too and then you need to always remove all data
            // from PGM and put fresh data (not keeping any already existing stream even unchanged

            try
            {
                // Get the active scene from m_objMixer
                m_objMixer.ScenesActiveGet(out string sourceSID, out int sourceSIndex, out IMElements sourceElements);
                // Get the active scene from m_objMixerPGM (default scene)
                m_objMixerPGM.ScenesActiveGet(out string pgmSID, out int pgmSIndex, out IMElements pgmElements);

                // Get the foreground element in PGM's active scene (default exist)
                MElement pgmForegroundElement = null;
                if (mElementsTree2.SelectedElement != null)
                {
                    pgmForegroundElement = mElementsTree2.SelectedElement;
                }
                else
                {
                    pgmElements.ElementsGetCount(out int existingCount);
                    for (int i = 0; i < existingCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "foreground")
                        {
                            pgmForegroundElement = element;
                            break;
                        }
                    }
                }
                if (pgmForegroundElement == null)
                {
                    throw new Exception("PGM foreground element not found.");
                }
                // Automatically select the foreground node in mElementsTree2
                mElementsTree2.SelectedElement = pgmForegroundElement;

                // Find the foreground element in the source scene
                MElement sourceForegroundElement = null;
                sourceElements.ElementsGetCount(out int sourceCount);
                for (int i = 0; i < sourceCount; i++)
                {
                    sourceElements.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        sourceForegroundElement = element;
                        break;
                    }
                }

                // List to store element-specific stream data (streamId, filePath, isLive, loopBool, pos, targetElement)
                List<(string streamId, string filePath, bool isLive, string loopBool, double pos, MElement targetElement)> elementStreamInfo =
                    new List<(string streamId, string filePath, bool isLive, string loopBool, double pos, MElement targetElement)>();

                // Recursively process all child and subchild elements under the source foreground
                if (sourceForegroundElement != null)
                {
                    void ProcessElements(IMElements parentElement, IMElements targetParent)
                    {
                        // Remove all existing elements under the target parent (PGM foreground)
                        ((IMElements)targetParent).ElementsGetCount(out int eCount);
                        for (int k = eCount - 1; k >= 0; k--)
                        {
                            ((IMElements)targetParent).ElementsGetByIndex(k, out MElement existingElement);
                            try
                            {
                                existingElement.ElementDetach(0.0);
                                // Dispose the element

                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error detaching element: {ex.Message}");
                            }
                        }
                        mElementsTree2.UpdateTree(false);

                        parentElement.ElementsGetCount(out int childCount);
                        for (int i = 0; i < childCount; i++)
                        {
                            parentElement.ElementsGetByIndex(i, out MElement childElement);
                            childElement.ElementGet(out string eType, out string eXML);

                            try
                            {
                                // Add the element to the target parent (PGM foreground or its subchildren)
                                MElement newElement;
                                ((IMElements)targetParent).ElementsAdd("", eType, eXML, out newElement, 0.0);

                                string exml = eXML.ToString();
                                Console.WriteLine($"Element XML: {exml}"); // Log raw XML for debugging
                                string streamId = Regex.Match(exml, @"stream_id=['""]([^'""]*)['""]").Groups[1].Value;
                                // Try extracting loop from XML with flexible regex
                                string loopBool = Regex.Match(exml, @"loop=['""]([^'""]*)['""]", RegexOptions.IgnoreCase).Groups[1].Value ?? null;

                                if (!string.IsNullOrEmpty(streamId))
                                {
                                    // Collect stream information
                                    m_objMixer.StreamsGetCount(out int streamCount);
                                    for (int j = 0; j < streamCount; j++)
                                    {
                                        m_objMixer.StreamsGetByIndex(j, out string currentStreamId, out MItem streamItem);
                                        if (currentStreamId == streamId && streamItem != null)
                                        {
                                            // Capture file position and file path
                                            streamItem.FilePosGet(out double pos);
                                            streamItem.FileNameGet(out string filePath);
                                            if (!string.IsNullOrEmpty(filePath))
                                            {
                                                // If loopBool is null, try to get loop setting from MItem
                                                if (string.IsNullOrEmpty(loopBool))
                                                {
                                                    try
                                                    {
                                                        ((IMProps)streamItem).PropsGet("loop", out string loopValue);
                                                        loopBool = loopValue?.ToLower() == "true" ? "true" : "false";
                                                    }
                                                    catch
                                                    {
                                                        loopBool = "false"; // Default if not found
                                                    }
                                                }
                                                // Store element-specific stream data
                                                elementStreamInfo.Add((streamId, filePath, filePath == "MLive", loopBool, pos, newElement));
                                                Console.WriteLine($"Stored streamId={streamId}, filePath={filePath}, isLive={filePath == "MLive"}, loopBool={loopBool}, pos={pos}");
                                            }
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"No streamId found in element XML");
                                }

                                // Recursively process child elements
                                ((IMElements)childElement).ElementsGetCount(out int subChildCount);
                                if (subChildCount > 0)
                                {
                                    ProcessElements((IMElements)childElement, (IMElements)newElement);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing element {i}: {ex.Message}");
                            }
                        }
                    }

                    // Start processing from the source foreground to the PGM foreground
                    ProcessElements((IMElements)sourceForegroundElement, (IMElements)pgmForegroundElement);

                    // Remove and dispose all existing streams in m_objMixerPGM
                    try
                    {
                        m_objMixerPGM.StreamsGetCount(out int pgmStreamCount);
                        for (int j = pgmStreamCount - 1; j >= 0; j--)
                        {
                            m_objMixerPGM.StreamsGetByIndex(j, out string streamId, out MItem streamItem);
                            if (streamItem != null)
                            {
                                try
                                {

                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error disposing stream {streamId}: {ex.Message}");
                                }
                            }
                            m_objMixerPGM.StreamsRemove(streamItem, 0.0); // Fixed: Use streamId, not streamItem
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error removing existing streams: {ex.Message}");
                    }

                    // Add all streams to m_objMixerPGM with element-specific settings
                    foreach (var stream in elementStreamInfo)
                    {
                        try
                        {
                            // Generate a unique streamId to avoid conflicts
                            string uniqueStreamId = $"{stream.streamId}_{Guid.NewGuid().ToString("N").Substring(0, 8)}";

                            if (stream.isLive)
                            {
                                m_objMixerPGM.StreamsAdd(uniqueStreamId, null, "live_src", "external_object='false'", out MItem pLive, 0.0);
                                Console.WriteLine($"Added live stream {uniqueStreamId}");
                            }
                            else
                            {
                                // Use element-specific loopBool and pos
                                string loopAttribute = stream.loopBool == "true" ? "loop=true" : "";
                                m_objMixerPGM.StreamsAdd(uniqueStreamId, null, stream.filePath, loopAttribute, out MItem pFile, 0.0);
                                pFile.FilePosSet(stream.pos, 1.0);
                                Console.WriteLine($"Added stream {uniqueStreamId}, filePath={stream.filePath}, loop={loopAttribute}, pos={stream.pos}");
                            }

                            // Update the element's XML with unique stream_id, loop, and pos
                            stream.targetElement.ElementGet(out string _, out string eXML);
                            string updatedXML = Regex.Replace(eXML, @"stream_id=['""][^'""]*['""]", $"stream_id='{uniqueStreamId}'");
                            updatedXML = Regex.Replace(updatedXML, @"loop=['""][^'""]*['""]", $"loop='{stream.loopBool}'", RegexOptions.IgnoreCase);
                            if (Regex.IsMatch(updatedXML, @"pos=['""][^'""]*['""]"))
                            {
                                updatedXML = Regex.Replace(updatedXML, @"pos=['""][^'""]*['""]", $"pos='{stream.pos}'");
                            }
                            else
                            {
                                updatedXML = updatedXML.Replace("/>", $" pos='{stream.pos}'/>");
                            }
                            stream.targetElement.ElementSet("", updatedXML, 0.0);
                            Console.WriteLine($"Updated element XML: stream_id={uniqueStreamId}, loop={stream.loopBool}, pos={stream.pos}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error adding stream {stream.streamId} for element: {ex.Message}");
                        }
                    }
                }

                // Apply transition by invoking a new view on the PGM scene
                try
                {
                    // Get the view element of the PGM scene
                    MElement pgmViewElement = null;
                    pgmElements.ElementsGetCount(out int pgmElementCount);
                    for (int i = 0; i < pgmElementCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "view")
                        {
                            pgmViewElement = element;
                            break;
                        }
                    }
                    if (pgmViewElement == null)
                    {
                        throw new Exception("PGM view element not found.");
                    }

                    // Create a new view XML and invoke transition
                    string viewXML = "<view show='true'/>"; // Simplified view to show all elements
                    pgmViewElement.ElementInvoke("set", viewXML, 2.0); // Apply transition over 2 seconds
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error applying transition: {ex.Message}");
                }

       // Verify elements were added
       ((IMElements)pgmForegroundElement).ElementsGetCount(out int newChildCount);
                Console.WriteLine($"Number of child elements under PGM foreground: {newChildCount}");

                // Update PGM controls and preview
                mElementsTree2.UpdateTree(true);
                mScenesCombo2.UpdateCombo();
                m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
                m_objMixerPGM.PreviewEnable("", 1, 1);
                m_objMixerPGM.ObjectStart(null);
                mFormatControl1.UpdateFormats_2ch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying scene to PGM: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnLIvesourceTest_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the active scene from m_objMixer
                m_objMixer.ScenesActiveGet(out string sourceSID, out int sourceSIndex, out IMElements sourceElements);

                // Get the active scene from m_objMixerPGM
                m_objMixerPGM.ScenesActiveGet(out string pgmSID, out int pgmSIndex, out IMElements pgmElements);

                // Get the foreground element in PGM's active scene
                MElement pgmForegroundElement = null;
                if (mElementsTree2.SelectedElement != null)
                {
                    pgmForegroundElement = mElementsTree2.SelectedElement;
                }
                else
                {
                    pgmElements.ElementsGetCount(out int existingCount);
                    for (int i = 0; i < existingCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "foreground")
                        {
                            pgmForegroundElement = element;
                            break;
                        }
                    }
                }
                if (pgmForegroundElement == null)
                {
                    throw new Exception("PGM foreground element not found.");
                }

                // Find the foreground element in the Source scene
                MElement sourceForegroundElement = null;
                sourceElements.ElementsGetCount(out int sourceCount);
                for (int i = 0; i < sourceCount; i++)
                {
                    sourceElements.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        sourceForegroundElement = element;
                        break;
                    }
                }

                if (sourceForegroundElement == null)
                {
                    throw new Exception("Source foreground element not found.");
                }

                // Dictionary to store stream information
                Dictionary<string, (string filePath, bool isLive, string deviceType, string deviceName, string deviceParam)> streamInfo = new Dictionary<string, (string, bool, string, string, string)>();

                // Process elements recursively
                void ProcessElements(IMElements parentElement, IMElements targetParent)
                {
                    parentElement.ElementsGetCount(out int childCount);
                    for (int i = 0; i < childCount; i++)
                    {
                        parentElement.ElementsGetByIndex(i, out MElement childElement);
                        childElement.ElementGet(out string eType, out string eXML);

                        try
                        {
                            // Add the element to the target parent
                            MElement newElement;
                            ((IMElements)targetParent).ElementsAdd("", eType, eXML, out newElement, 0.0);

                            string streamId = Regex.Match(eXML, @"stream_id='([^']*)'").Groups[1].Value;
                            if (!string.IsNullOrEmpty(streamId))
                            {
                                m_objMixer.StreamsGetCount(out int streamCount);
                                for (int j = 0; j < streamCount; j++)
                                {
                                    m_objMixer.StreamsGetByIndex(j, out string currentStreamId, out MItem streamItem);
                                    streamItem.ItemTypeGet(out eMItemType iType);
                                    if (currentStreamId == streamId && streamItem != null)
                                    {
                                        streamItem.FileNameGet(out string filePath);
                                        string deviceType = "", deviceName = "", deviceParam = "";
                                        int dIndex = 0;

                                        if (filePath.Contains("MLive"))
                                        {
                                                                                       
                                            streamItem.ItemInnerGet(out object liveSource);
                                            if (liveSource is IMDevice device)
                                            {
                                               
                                                device.DeviceGet(deviceType, out deviceName, out deviceParam, out dIndex);
                                            }
                                            if (!streamInfo.ContainsKey(streamId))
                                            {
                                                streamInfo.Add(streamId, (filePath, true, deviceType, deviceName, deviceParam));
                                            }
                                        }
                                       // break;
                                    }
                                }
                            }

                            // Recursively process child elements
                            ((IMElements)childElement).ElementsGetCount(out int subChildCount);
                            if (subChildCount > 0)
                            {
                                ProcessElements((IMElements)childElement, (IMElements)newElement);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error processing element {i}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

                // Start processing from the source foreground to the PGM foreground
                ProcessElements((IMElements)sourceForegroundElement, (IMElements)pgmForegroundElement);

                // Add live streams to m_objMixerPGM using MLiveControl configuration
                foreach (var stream in streamInfo)
                {
                    try
                    {
                        // Check if stream already exists in m_objMixerPGM
                        m_objMixerPGM.StreamsGetCount(out int pgmStreamCount);
                        bool streamExists = false;
                        for (int j = 0; j < pgmStreamCount; j++)
                        {
                            m_objMixerPGM.StreamsGetByIndex(j, out string existingStreamId, out MItem _);
                            if (existingStreamId == stream.Key)
                            {
                                streamExists = true;
                                break;
                            }
                        }

                        if (!streamExists && stream.Value.isLive)
                        {
                            // Create and configure a new MLiveClass instance
                            MLiveClass liveSource = new MLiveClass();
                            liveSource.DeviceGetByIndex(0, "video", 0, out string strName, out string Desc);
                            liveSource.DeviceSet("video", strName, Desc);
                            IMDevice m_PDevice;
                            m_PDevice = (IMDevice)liveSource;
                            m_PDevice.DeviceSet("video", strName, Desc);
                            liveSource.PreviewWindowSet("", panel15.Handle.ToInt32());
                            liveSource.PreviewEnable("", 1, 1);

                            ((IMObject)m_PDevice).ObjectStart(null);

                            liveSource.ObjectStart(null);

                            // Add to m_objMixerPGM with transition settings from MStreamsList
                            // string strTrans = mStreamsList.Transition != "" ? $" transition='{mStreamsList.Transition}'" : "";
                           MLiveControl mlc = new MLiveControl();
                            
                            liveSource.DeviceSet("video",(string)mlc.comboBoxVideo.SelectedItem, "");
                            m_objMixerPGM.StreamsAdd("stream_000", liveSource, "live_src", $"external_object=false", out MItem pLive, 0.0);

                            // Update MLiveControl with the new live source
                            // mLiveControl.SetControlledObject(liveSource);

                            // Select the newly added stream in MStreamsList
                            // mStreamsList.SelectFile(pLive);
                            // mStreamsList.UpdateList(true);

                           // if (pLive != null) Marshal.ReleaseComObject(pLive);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding live stream {stream.Key}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Update PGM controls and preview
                mElementsTree2.UpdateTree(true);
                mScenesCombo2.UpdateCombo();
                m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
                m_objMixerPGM.PreviewEnable("", 1, 1);
                m_objMixerPGM.ObjectStart(null);
                mFormatControl1.UpdateFormats_2ch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in live source operation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            //    
            Dictionary<string, string> streamIdLiveName = new Dictionary<string, string>(); // Map source streamId to its live source name 
            string mscene = "scene_000";
            try
            {
                double pos = 0.0;
                string loopBool = "";
                MItem pgmItem;
                // Get the active scene from m_objMixer
                m_objMixer.ScenesActiveGet(out string sourceSID, out int sourceSIndex, out IMElements sourceElements);
                m_objMixer.StreamsBackgroundGet(out string BGPath, out MItem pBG);
                // Get the active scene from m_objMixerPGM (default scene)
                m_objMixerPGM.ScenesActiveGet(out string pgmSID0, out int pgmSIndex, out IMElements pgmElements0);
                m_objMixerPGM.ScenesGetCount(out int sCount);
                for (int i = 0; i < sCount; i++)
                {
                    m_objMixerPGM.ScenesGetByIndex(i, out string pgmSID, out IMElements pgmItem0);
                    if (pgmSID != "scene_000")
                    {
                        m_objMixerPGM.ScenesRemove(pgmSID);
                        mElementsTree2.UpdateTree(false);
                        mScenesCombo2.Update();
                    }
                    else { continue; }
                }

                mscene = pgmSID0;
                mScenesCombo1.UpdateCombo();
                m_objMixer.ScenesActiveSet(mscene, "");

                m_objMixerPGM.ScenesAdd("", ref sourceSID, out IMElements pgmElements);
                m_objMixerPGM.ScenesActiveSet(sourceSID, "");



                mScenesCombo2.UpdateCombo();

                //  m_objMixerPGM.ScenesActiveGet(out string pgmSID, out int pgmSIndex, out IMElements pgmElements);
                // Get the foreground element in PGM's active scene (default exist)                
                MElement pgmForegroundElement = null;
                if (mElementsTree2.SelectedElement != null)
                {
                    pgmForegroundElement = mElementsTree2.SelectedElement;
                }
                else
                {
                    pgmElements.ElementsGetCount(out int existingCount);
                    for (int i = 0; i < existingCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "foreground")
                        {
                            pgmForegroundElement = element;
                            break;
                        }
                    }
                }
                if (pgmForegroundElement == null)
                {
                    throw new Exception("PGM foreground element not found.");
                }
                // Automatically select the foreground node in mElementsTree2
                mElementsTree2.SelectedElement = pgmForegroundElement;
                // Find the foreground element in the source scene
                MElement sourceForegroundElement = null;
                sourceElements.ElementsGetCount(out int sourceCount);
                for (int i = 0; i < sourceCount; i++)
                {
                    sourceElements.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        sourceForegroundElement = element;
                        break;
                    }
                }

                // Dictionary to store streamID to file path or live source mappings
                Dictionary<string, (string filePath, bool isLive)> streamInfo = new Dictionary<string, (string, bool)>();

                // Recursively process all child and subchild elements under the source foreground
                if (sourceForegroundElement != null)
                {
                    void ProcessElements(IMElements parentElement, IMElements targetParent)
                    {
                        // count and remove existing elements
                        // Remove all existing elements under the target parent (PGM foreground)
                        ((IMElements)targetParent).ElementsGetCount(out int eCount);
                        for (int k = eCount - 1; k >= 0; k--)
                        {
                            ((IMElements)targetParent).ElementsGetByIndex(k, out MElement existingElement);
                            existingElement.ElementDetach(0.0);
                        }
                        mElementsTree2.UpdateTree(false);

                        parentElement.ElementsGetCount(out int childCount);
                        for (int i = 0; i < childCount; i++)
                        {
                            parentElement.ElementsGetByIndex(i, out MElement childElement);
                            childElement.ElementGet(out string eType, out string eXML);

                            try
                            {
                                // Add the element to the target parent (PGM foreground or its subchildren)
                                MElement newElement;
                                ((IMElements)targetParent).ElementsAdd("", eType, eXML, out newElement, 0.0);

                                //if (eType == "video")
                                //{

                                //string xmlString = eXML.ToString();
                                //// Parse the XML string
                                //XElement root = XElement.Parse(xmlString);
                                //// Find the video element and get the stream_id attribute
                                //string streamId = root.Element("video").Attribute("stream_id").Value;

                                string exml = eXML.ToString();
                                string streamId = Regex.Match(exml, @"stream_id='([^']*)'").Groups[1].Value;

                                if (!string.IsNullOrEmpty(streamId))
                                {
                                    // Collect stream information
                                    m_objMixer.StreamsGetCount(out int streamCount);
                                    for (int j = 0; j < streamCount; j++)
                                    {
                                        m_objMixer.StreamsGetByIndex(j, out string currentStreamId, out MItem streamItem);
                                        if (currentStreamId == streamId && streamItem != null)
                                        {
                                            streamItem.FilePosGet(out pos);
                                            ((IMProps)streamItem).PropsGet("loop", out loopBool);
                                            streamItem.FileNameGet(out string filePath);

                                            if (!string.IsNullOrEmpty(filePath) && !streamInfo.ContainsKey(streamId))
                                            {
                                                streamInfo.Add(streamId, (filePath, filePath.StartsWith("MLive")));
                                            }
                                            break;
                                        }
                                    }
                                }
                                //}

                                // Recursively process child elements
                                ((IMElements)childElement).ElementsGetCount(out int subChildCount);
                                if (subChildCount > 0)
                                {
                                    ProcessElements((IMElements)childElement, (IMElements)newElement);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing element {i}: {ex.Message}");
                            }
                        }
                    }

                    // Start processing from the source foreground to the PGM foreground
                    ProcessElements((IMElements)sourceForegroundElement, (IMElements)pgmForegroundElement);

                    // Add streams to m_objMixerPGM

                    foreach (var stream in streamInfo)
                    {
                        try
                        {
                            // Check if stream already exists in m_objMixerPGM
                            m_objMixerPGM.StreamsGetCount(out int pgmStreamCount);
                            Dictionary<string, string> streamIdMapping = new Dictionary<string, string>(); // Map source streamId to new PGM streamId
                            int liveSourceCounter = 1;
                            bool streamExists = false;
                            for (int j = 0; j < pgmStreamCount; j++)
                            {
                                m_objMixerPGM.StreamsGetByIndex(j, out string existingStreamId, out pgmItem);
                                if (existingStreamId.StartsWith("MLive"))
                                {
                                    string numberPart = existingStreamId.Replace("MLive", "");
                                    if (int.TryParse(numberPart, out int number))
                                    {
                                        liveSourceCounter = Math.Max(liveSourceCounter, number + 1);
                                    }
                                }

                                if (existingStreamId == stream.Key)
                                {
                                    //if you want any existing streams to be added again make streamexist false,
                                    //if set to true existing streams will no be added new position will also not updated
                                    streamExists = true;
                                    break;
                                }
                            }
                            if (!streamExists)
                            {
                                if (stream.Value.isLive)
                                {


                                    string mpSource = $"MLive{liveSourceCounter:D3}";
                                    streamIdMapping.Add(stream.Key, mpSource);

                                    //m_objMixerPGM.StreamsAdd(stream.Key, null, "", "live", out MItem plive, 0.0);

                                    // m_objMixerPGM.StreamsAdd(stream.Key, null, "live_src", "external_object='false'", out MItem pLive, 0.0);
                                    if (liveSourceCounter > 1)
                                    {
                                        m_objMixerPGM.StreamsAdd(stream.Key, null, "mp://" + mpSource, "", out MItem pLive, 0.0);
                                    }
                                    else { m_objMixerPGM.StreamsAdd(stream.Key, null, "mp://MLive", "", out MItem pLive, 0.0); }
                                    liveSourceCounter++;
                                }
                                else
                                {
                                    string loopAttribute = loopBool == "true" ? "loop=true" : "";
                                    m_objMixerPGM.StreamsAdd(stream.Key, null, stream.Value.filePath, loopAttribute, out MItem pFile, 0.0);
                                    pFile.FilePosSet(pos, 1.0);
                                    // Set position on the newly added stream
                                    //m_objMixerPGM.StreamsAdd(stream.Key, null, stream.Value.filePath, "loop=true", out MItem pFile, 0.0);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error adding stream {stream.Key}: {ex.Message}");
                        }
                    }
                }
                // Apply transition by invoking a new view on the PGM scene
                try
                {
                    // Get the view element of the PGM scene
                    MElement pgmViewElement = null;
                    pgmElements.ElementsGetCount(out int pgmElementCount);
                    for (int i = 0; i < pgmElementCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "view")
                        {
                            pgmViewElement = element;
                            break;
                        }
                    }
                    if (pgmViewElement == null)
                    {
                        throw new Exception("PGM view element not found.");
                    }
                    // Create a new view XML and invoke transition
                    string viewXML = "<view show='true'/>"; // Simplified view to show all elements
                    pgmViewElement.ElementInvoke("select", viewXML, 2.0); // Apply transition over 1 second
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error applying transition: {ex.Message}");
                }
                // Verify elements were added
                ((IMElements)pgmForegroundElement).ElementsGetCount(out int newChildCount);
                Console.WriteLine($"Number of child elements under PGM foreground: {newChildCount}");
                // Update PGM controls and preview
                mElementsTree2.UpdateTree(true);
                mScenesCombo2.UpdateCombo();
                m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
                m_objMixerPGM.PreviewEnable("", 1, 1);
                m_objMixerPGM.ObjectStart(null);
                mFormatControl1.UpdateFormats_2ch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying scene to PGM: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // m_objMixerPGM.ScenesActiveGet(out string ScID,out int Scindex,out IMElements ScElements);


        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                m_objMixer.PreviewWindowSet("", panel1.Handle.ToInt32());
                m_objMixer.PreviewEnable("", 1, 1);
                m_objMixer.ObjectStart(null);
                //m_objMixerPGM = m_objMixer; 
            }
            else { button11.PerformClick(); }

        }

        private void trackBar2_ValueChanged(object sender, EventArgs e)
        {
            //button9.PerformClick();
            if (trackBar2.Value == 1)
            {
                button9.PerformClick();
                try
                {
                    //(m_objLive as IMObject).ObjectClose();
                    m_objLive.DeviceSet("mplink", "mp://exMixerPGM", "");
                    m_objLive.PreviewWindowSet("", panel19.Handle.ToInt32());
                    m_objLive.PreviewEnable("", 0, 1);
                    m_objLive.ObjectStart(null); //



                }
                catch { }

            }
            if (trackBar2.Value == 0)
            {
                try
                {
                    // (m_objLive as IMObject).ObjectClose();                    
                    m_objLive.DeviceSet("mplink", "mp://exMixer", "");
                    m_objLive.PreviewWindowSet("", panel19.Handle.ToInt32());
                    m_objLive.PreviewEnable("", 0, 1);
                    m_objLive.ObjectStart(null); //
                }
                catch { }
            }
            // Marshal.ReleaseComObject(m_objLive);
            //mRenderersList1.SetSourceObject(m_objLive);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnSceneAdd_Click(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Controls.Count < 12)
            {

                IMElements pNewScene;
                // Create an instance of the popup form

                PopupForm popupForm = new PopupForm();
                // Display the popup form and capture the result
                popupForm.ShowDialog();
                // If the user clicked the submit button in the popup form, update the textbox in the main form
                strName = popupForm.scenename; //"mixer_scene";
                m_objMixer.ScenesAdd("", ref strName, out pNewScene);
                mScenesCombo1.UpdateCombo();
                CreateDynamicButton();
            }
            else
            {
                MessageBox.Show("Restricted to 12 scenes");
            }
        }
        private void CreateDynamicButton()
        {
            // btncount++;
            //comboBox1.Items.Add("DB:-" + btncount.ToString());
            System.Windows.Forms.Button newButton = new System.Windows.Forms.Button();
            // Set properties for the new button
            newButton.Text = mScenesCombo1.Items[mScenesCombo1.Items.Count - 1].ToString();
            newButton.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            newButton.Size = new Size(82, 164);
            newButton.FlatStyle = FlatStyle.Flat;
            newButton.FlatAppearance.BorderSize = 0;
            newButton.BackColor = Color.FromArgb(165, 157, 132);
            newButton.Font = new System.Drawing.Font("Jura", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            newButton.ForeColor = Color.White;
            newButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(215, 211, 191);
            newButton.FlatAppearance.BorderColor = Color.LightSlateGray;  //Color.FromArgb(149, 165, 166);
            newButton.Image = global::exMixer.Properties.Resources.icons8_preview_24;
            newButton.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            newButton.Click += new EventHandler(DynamicButton_Click);
            // Add the new button to a container control
            flowLayoutPanel1.Controls.Add(newButton);
        }
        private void CreateDynamicButton(int i)
        {
            System.Windows.Forms.Button newButton = new System.Windows.Forms.Button();
            // Set properties for the new button
            newButton.Text = mScenesCombo1.Items[i].ToString();
            newButton.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            newButton.Size = new Size(80, 80);
            newButton.FlatStyle = FlatStyle.Flat;
            newButton.FlatAppearance.BorderSize = 0;
            newButton.BackColor = Color.FromArgb(165, 157, 132);
            newButton.Font = new System.Drawing.Font("Jura", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            newButton.ForeColor = Color.White;
            newButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(215, 211, 191);
            newButton.FlatAppearance.BorderColor = Color.LightSlateGray; //Color.FromArgb(149, 165, 166);
            newButton.Image = global::exMixer.Properties.Resources.Aur_64px;
            newButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            newButton.Click += new EventHandler(DynamicButton_Click);
            // Add the new button to a container control
            flowLayoutPanel1.Controls.Add(newButton);
        }
        //Dynamic Button ClickEvent Handler
        private void DynamicButton_Click(object sender, EventArgs e)
        {
            // Get the text of the button clicked
            System.Windows.Forms.Button clickedButton = (System.Windows.Forms.Button)sender;
            string buttonText = clickedButton.Text;
            // Handle the click event for the dynamic button
            mScenesCombo1.SelectedItem = buttonText;
            //check all buttons and change the color of clicked one
            foreach (var control in this.flowLayoutPanel1.Controls)
            {
                ((System.Windows.Forms.Button)control).BackColor = Color.FromArgb(2, 176, 117);
                ((System.Windows.Forms.Button)control).Enabled = true;

            }
            clickedButton.BackColor = Color.Crimson;
            clickedButton.FlatStyle = FlatStyle.Flat;
            clickedButton.FlatAppearance.BorderColor = Color.Gray;
            clickedButton.Enabled = false;
            int nodeIndex = mElementsTree1.Nodes[0].Nodes.Count;
            if (nodeIndex > 0)
            {
                lblTopMost.Text = mElementsTree1.Nodes[0].LastNode.Text;
            }
            else { }
        }
        private void InitializeNDIRendererAndMixer()
        {
            try
            {
                // Initialize master mixer to combine m_objMixer and m_objMixerPGM
                m_masterMixer = new MMixerClass();
                m_masterMixer.ObjectStart(null);

                // Add m_objMixer as a stream to the master mixer
                MItem streamMixerItem;

                m_masterMixer.StreamsAdd("exmixer", null, "mp://exMixer", "", out MItem pLive, 0.0);
                m_masterMixer.StreamsAdd("exmixer", null, "mp://exMixerPGM", "", out MItem pLivePGM, 0.0);



                //streamMixerItem.FilePlayStart(); // Enable m_objMixer by default
                //Console.WriteLine($"Added m_objMixer to master mixer with ID: {mixerStreamId}");

                //// Add m_objMixerPGM as a stream to the master mixer
                //MItem streamPGMItem;
                //m_masterMixer.StreamsAdd("mixer_pgm", m_objMixerPGM, "", "", out streamPGMItem, 0.0);
                //mixerPGMStreamId = "mixer_pgm";
                //streamPGMItem.FilePlayStart();
                ////streamPGMItem.StreamPlay(0, 0); // Disable m_objMixerPGM by default
                //Console.WriteLine($"Added m_objMixerPGM to master mixer with ID: {mixerPGMStreamId}");

                // Initialize NDI renderer
                m_ndiRenderer = new MRendererClass();
                m_ndiRenderer.DeviceSet("renderer", "NDI Renderer", "");
                m_ndiRenderer.PropsSet("line-out", "Mixer_NDI_Output");
                m_ndiRenderer.PropsSet("ndi_auto_connect", "0"); // Manual connection control
                m_ndiRenderer.PropsSet("ndi_hwaccel", "1"); // Enable hardware acceleration
                m_ndiRenderer.PropsSet("renderer_mode", "1"); // Use FrameStore mode
                m_ndiRenderer.ObjectStart(m_masterMixer);
                isNdiRendererStarted = true;
                Console.WriteLine("NDI Renderer initialized with master mixer");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing NDI Renderer or Mixer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (m_masterMixer == null)
                {
                    MessageBox.Show("Master Mixer not initialized. Click Button1 to initialize.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get streams by iterating and checking IDs
                MItem streamMixer = null, streamPGM = null;
                m_masterMixer.StreamsGetCount(out int streamCount);
                for (int i = 0; i < streamCount; i++)
                {
                    m_masterMixer.StreamsGetByIndex(i, out string _, out MItem streamItem);
                    ((IMProps)streamItem).PropsGet("id", out string streamId);
                    if (streamId == mixerStreamId)
                        streamMixer = streamItem;
                    else if (streamId == mixerPGMStreamId)
                        streamPGM = streamItem;
                }

                if (streamMixer == null || streamPGM == null)
                {
                    throw new Exception("Could not find mixer or PGM stream in master mixer.");
                }

                // Get foreground and video elements
                m_masterMixer.ScenesActiveGet(out string pgmSIDMaster, out int pgmSIndexMaster, out IMElements masterScene);
                MElement foregroundElement = null;
                masterScene.ElementsGetCount(out int existingCount);
                for (int i = 0; i < existingCount; i++)
                {
                    masterScene.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        foregroundElement = element;
                        break;
                    }
                }

                if (foregroundElement == null)
                {
                    throw new Exception("Foreground element not found in master mixer scene.");
                }

                MElement mixerVideoElement = null, pgmVideoElement = null;
                ((IMElements)foregroundElement).ElementsGetCount(out int childCount);
                for (int i = 0; i < childCount; i++)
                {
                    ((IMElements)foregroundElement).ElementsGetByIndex(i, out MElement childElement);
                    childElement.ElementGet(out string _, out string eXML);
                    string streamId = Regex.Match(eXML, @"stream_id='([^']*)'").Groups[1].Value;
                    if (streamId == mixerStreamId)
                        mixerVideoElement = childElement;
                    else if (streamId == mixerPGMStreamId)
                        pgmVideoElement = childElement;
                }

                if (trackBar2.Value == 0)
                {
                    // Enable mp://exMixer, disable mp://exMixerPGM
                    ((IMProps)streamMixer).PropsSet("show", "1");
                    ((IMProps)streamPGM).PropsSet("show", "0");
                    if (mixerVideoElement != null)
                        mixerVideoElement.ElementSet("", $"stream_id='{mixerStreamId}' h=1 w=1 show=1", 0.5); // 0.5s transition
                    if (pgmVideoElement != null)
                        pgmVideoElement.ElementSet("", $"stream_id='{mixerPGMStreamId}' h=1 w=1 show=0", 0.5);
                    Console.WriteLine("Switched preview and NDI output to mp://exMixer");
                }
                else if (trackBar2.Value == 1)
                {
                    // Enable mp://exMixerPGM, disable mp://exMixer
                    ((IMProps)streamMixer).PropsSet("show", "0");
                    ((IMProps)streamPGM).PropsSet("show", "1");
                    if (mixerVideoElement != null)
                        mixerVideoElement.ElementSet("", $"stream_id='{mixerStreamId}' h=1 w=1 show=0", 0.5);
                    if (pgmVideoElement != null)
                        pgmVideoElement.ElementSet("", $"stream_id='{mixerPGMStreamId}' h=1 w=1 show=1", 0.5);
                    Console.WriteLine("Switched preview and NDI output to mp://exMixerPGM");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error switching preview and NDI output: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void timer_Time_Tick(object sender, EventArgs e)
        {
            
                try
                {
                    this.lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
                    this.lblDate.Text = DateTime.Now.ToString("dddd , MMM dd yyyy");
                    TimeSpan elapsedTime = DateTime.Now - startTime;
                    lblSession.Text = $"{elapsedTime.Hours:D2}:{elapsedTime.Minutes:D2}:{elapsedTime.Seconds:D2}";
                    //lblSession.Text = $"{elapsedTime.Hours:D2}:{elapsedTime.Minutes:D2}:{elapsedTime.Seconds:D2}:{elapsedTime.Milliseconds:D2}";
                    //if (elapsedTime.Seconds == 10)
                    //{ btnLoadCG.PerformClick(); }

                    //if (mElementsTree1.Nodes[0].Nodes.Count > 1)
                    //{
                    //    string filelength = mFileSeeking1.FilePos.ToString();
                    //    string secondpart = filelength.Split('/')[1].Trim();
                    //    lblFilePos.Text = $"{secondpart:D3}";
                    //    string firstPart = filelength.Split('/')[0].Trim();
                    //    lblTimeElapsed.Text = firstPart;
                    //    MItem pItem = mMixerList1.SelectedItem;
                    //    if (pItem != null)
                    //    {
                    //        IMFile pFile = (IMFile)pItem;
                    //        pFile.FilePosGet(out double fPosition);
                    //        pFile.FileInOutGet(out double din, out double dout, out double duration);
                    //        if (duration < fPosition + .1200)
                    //        {
                    //            pFile.FilePlayStop(0);
                    //        }
                    //        else { return; }
                    //    }
                    //}
                }
                catch { }
           
        }

        private void mMixerList1_OnMixerSelChanged_1(object sender, EventArgs e)
        {
            System.Windows.Forms.ListView listView = (System.Windows.Forms.ListView)sender;
            if (listView.SelectedItems.Count > 0)
            {
                mFileSeeking1.Enabled = true;
                mFileSeeking1.SetControlledObject(listView.SelectedItems[0].Tag);
                mFileState1.Enabled = true;
                mFileState1.SetControlledObject(listView.SelectedItems[0].Tag);
                buttonAddCurrent.Enabled = (mElementsTree1.SelectedElement != null);
                //MCHROMAKEYLib.MChromaKey2 objChromaKey = GetChromakeyFilter(listView.SelectedItems[0].Tag);
                System.Windows.Forms.ListView.SelectedListViewItemCollection coll = listView.SelectedItems;
              //  lblFileName.Text = listView.SelectedItems[0].SubItems[7].Text;
               // btnGetMetadata.Enabled = true;

                //buttonChromaProps.Enabled = checkBoxCK.Checked;
            }
            else
            {
                mFileSeeking1.Enabled = true;
                mFileSeeking1.SetControlledObject(m_objMixer);
                buttonAddCurrent.Enabled = false;
                checkBoxCK.Checked = false;
                mFileState1.Enabled = true;
                mFileState1.SetControlledObject(m_objMixer);
               // btnGetMetadata.Enabled = false;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (mMixerList1.SelectedItem != null)
            {
                MItem pItem01 = mMixerList1.SelectedItem;
                pItem01.FileInOutGet(out double dblIn, out double dblOut, out double dblFileLen);
                pItem01.FilePosGet(out double dblFilePos);
                // Calculate remaining time
                double remainingTime = Math.Max(0, dblFileLen - dblFilePos);
                TimeSpan time = TimeSpan.FromSeconds(remainingTime);

                // Format the time display
                string millisecondsDisplay;
                if (time.Milliseconds >= 10)
                {
                    millisecondsDisplay = $":{(time.Milliseconds / 10):D2}"; // Show centiseconds
                }
                else
                {
                    millisecondsDisplay = ""; // Don't show milliseconds if less than 10ms
                }

                // More precise calculation (avoids integer division artifacts)
                int centiseconds = (int)Math.Round(time.TotalMilliseconds / 10.0);
                centiseconds = Math.Max(0, Math.Min(99, centiseconds)); // Clamp to 0-99

                // Update countdown display
                lblCountDown.Text = $"{time.Hours:D2}:{time.Minutes:D2}:{time.Seconds:D2}:{(centiseconds):D3}";
                //lblCountDown.Text = $"{time.Hours:D2}:{time.Minutes:D2}:{time.Seconds:D2}:{(millisecondsDisplay):D2}";

                // Calculate color transition based on playback progress
                double playbackProgress = dblFilePos / dblFileLen; // 0.0 to 1.0

                // Ensure we stay within bounds
                playbackProgress = Math.Max(0.0, Math.Min(1.0, playbackProgress));

                // Calculate intermediate color (green to red)
                int red = (int)(255 * playbackProgress);
                int green = 255 - red;
                lblCountDown.ForeColor = Color.FromArgb(red, green, 50);

                // Stop timer if we've reached the end
                if (remainingTime <= 0)
                {
                    timer1.Stop();
                    lblCountDown.ForeColor = Color.Red; // Ensure it's fully red at end
                }
                if (time.TotalMilliseconds < 0)
                {
                    timer1.Stop();
                    timer1.Enabled = false;
                    timer1.Enabled = true;
                    timer1.Start();
                }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Controls.Count < 12)
            {
                IMElements pNewScene;

                // Create an instance of the popup form
                PopupForm popupForm = new PopupForm();
                // Display the popup form and capture the result
                popupForm.ShowDialog();
                // If the user clicked the submit button in the popup form, update the textbox in the main form
                strName = popupForm.scenename; //"mixer_scene";
                                               //string strName = "mixer_scene";
                m_objMixer.ScenesAdd("copy_active='true'", ref strName, out pNewScene);
                mScenesCombo1.UpdateCombo();
                CreateDynamicButton();
            }
            else
            { MessageBox.Show("You cannot add more than 12 scenes"); }
        }

        private void button15_Click(object sender, EventArgs e)
        {

            if (mScenesCombo1.SelectedIndex >= 0)
            {
                try
                {
                    //   m_objMixer.ScenesRemove(mScenesCombo1.SelectedItem.ToString());
                }
                catch (Exception)
                { }

            }

            //Remove ComboBox Scene Entry
            if (mScenesCombo1.SelectedIndex >= 1)
            {
                try
                {
                    flowLayoutPanel1.Controls.RemoveAt(mScenesCombo1.SelectedIndex);
                    m_objMixer.ScenesRemove(mScenesCombo1.SelectedItem.ToString());
                }
                catch (System.Exception) { }
                mScenesCombo1.UpdateCombo();
            }
        }

        private void btnSceneRename_Click(object sender, EventArgs e)
        {
            if (mScenesCombo1.SelectedIndex > -1)
            {
                IMElements pNewScene;
                // Create an instance of the popup form
                PopupForm popupForm = new PopupForm();
                // Display the popup form and capture the result
                popupForm.ShowDialog();
                // If the user clicked the submit button in the popup form, update the textbox in the main form
                strName = popupForm.scenename; //"mixer_scene";
                m_objMixer.ScenesAdd("copy_active='true'", ref strName, out pNewScene);
                if (mScenesCombo1.SelectedIndex >= 1)
                {
                    try
                    {
                        flowLayoutPanel1.Controls.RemoveAt(mScenesCombo1.SelectedIndex);
                        m_objMixer.ScenesRemove(mScenesCombo1.SelectedItem.ToString());
                    }
                    catch (System.Exception) { }
                    mScenesCombo1.UpdateCombo();
                }
                mScenesCombo1.UpdateCombo();
                CreateDynamicButton();
            }
        }
       
        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                // Initialize master mixer
                if (m_masterMixer == null)
                {
                    m_masterMixer = new MMixerClass();
                    m_masterMixer.ObjectStart(null);
                }

                // Clear existing streams
                m_masterMixer.StreamsGetCount(out int streamCount);
                for (int i = streamCount - 1; i >= 0; i--)
                {
                    m_masterMixer.StreamsGetByIndex(i, out string _,out MItem streamItem);
                    m_masterMixer.StreamsRemove(streamItem,0.0);
                }

                // Add m_objMixer as a stream to the master mixer using mp://
                MItem streamMixerItem;
                m_masterMixer.StreamsAdd(mixerStreamId, null, "mp://exMixer", "show=1", out streamMixerItem, 0.0);
                ((IMProps)streamMixerItem).PropsSet("show", "1"); // Enable m_objMixer by default
                Console.WriteLine($"Added mp://exMixer to master mixer with ID: {mixerStreamId}");

                // Add m_objMixerPGM as a stream to the master mixer using mp://
                MItem streamPGMItem;
                m_masterMixer.StreamsAdd(mixerPGMStreamId, null, "mp://exMixerPGM", "show=0", out streamPGMItem, 0.0);
                ((IMProps)streamPGMItem).PropsSet("show", "0"); // Disable m_objMixerPGM by default
                Console.WriteLine($"Added mp://exMixerPGM to master mixer with ID: {mixerPGMStreamId}");

                // Configure master mixer scene
                IMElements masterScene;
                m_masterMixer.ScenesActiveGet(out string pgmSIDMaster, out int pgmSIndexMaster, out masterScene);

                // Find or create foreground element
                MElement foregroundElement = null;
                masterScene.ElementsGetCount(out int existingCount);
                for (int i = 0; i < existingCount; i++)
                {
                    masterScene.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        foregroundElement = element;
                        break;
                    }
                }

                if (foregroundElement == null)
                {
                    masterScene.ElementsAdd("", "foreground", "", out foregroundElement, 0.0);
                }

                // Add or update video elements for each stream
                MElement mixerVideoElement = null, pgmVideoElement = null;
                ((IMElements)foregroundElement).ElementsGetCount(out int childCount);
                for (int i = 0; i < childCount; i++)
                {
                    ((IMElements)foregroundElement).ElementsGetByIndex(i, out MElement childElement);
                    childElement.ElementGet(out string _, out string eXML);
                    string streamId = Regex.Match(eXML, @"stream_id='([^']*)'").Groups[1].Value;
                    if (streamId == mixerStreamId)
                        mixerVideoElement = childElement;
                    else if (streamId == mixerPGMStreamId)
                        pgmVideoElement = childElement;
                }

                // Add video elements if they don't exist
                if (mixerVideoElement == null)
                {
                    ((IMElements)foregroundElement).ElementsAdd("", "video", $"stream_id='{mixerStreamId}' h=1 w=1 show=1", out mixerVideoElement, 0.0);
                }
                else
                {
                    mixerVideoElement.ElementSet("", $"stream_id='{mixerStreamId}' h=1 w=1 show=1", 0.0);
                }

                if (pgmVideoElement == null)
                {
                    ((IMElements)foregroundElement).ElementsAdd("", "video", $"stream_id='{mixerPGMStreamId}' h=1 w=1 show=0", out pgmVideoElement, 0.0);
                }
                else
                {
                    pgmVideoElement.ElementSet("", $"stream_id='{mixerPGMStreamId}' h=1 w=1 show=0", 0.0);
                }

                // Set up preview in panel15
                m_masterMixer.PreviewWindowSet("", panel15.Handle.ToInt32());
                m_masterMixer.PreviewEnable("", 1, 1);
                m_masterMixer.ScenesActiveSet("scene_000", "");

                // Update format control (assuming this is necessary for your setup)
                mFormatControl1.UpdateFormats_2ch();

                // Initialize NDI renderer if not already initialized
                if (m_ndiRenderer == null)
                {
                    m_ndiRenderer = new MRendererClass();
                    m_ndiRenderer.DeviceSet("renderer", "NDI Renderer", "");
                    m_ndiRenderer.PropsSet("line-out", "Mixer_NDI_Output");
                    m_ndiRenderer.PropsSet("ndi_auto_connect", "0"); // Manual connection control
                    m_ndiRenderer.PropsSet("ndi_hwaccel", "1"); // Enable hardware acceleration
                    m_ndiRenderer.PropsSet("renderer_mode", "1"); // Use FrameStore mode
                    m_ndiRenderer.ObjectStart(m_masterMixer);
                    isNdiRendererStarted = true;
                    Console.WriteLine("NDI Renderer initialized with master mixer");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing NDI Renderer or Mixer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mElementsTree2_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
        MPreviewClass prev = new MPreviewClass();
        MPreviewClass prev1 = new MPreviewClass();
        private void button25_Click(object sender, EventArgs e)
        {

           (m_objLive as IMObject).ObjectClose();
            m_objLive.DeviceSet("mplink","mp://exMixer","");
            m_objLive.PreviewWindowSet("", panel19.Handle.ToInt32());
            m_objLive.PreviewEnable("", 1, 1);
            m_objLive.ObjectStart(null); //

            //m_objMixerPGM = m_objMixer;
            //prev.PreviewWindowSet("", panel1.Handle.ToInt32());
            //prev.PreviewEnable("", 1, 1);
            //prev.ObjectStart(m_objMixerPGM); // start the 1st preview
            //prev1.PreviewWindowSet("", panel19.Handle.ToInt32());
            //prev1.PreviewEnable("", 0, 1);
            //prev1.ObjectStart(m_objMixer); // start the 2nd preview

            //mFormatControl1.UpdateFormats_2ch();


        }

        private void button26_Click(object sender, EventArgs e)
        {

            //    
            Dictionary<string, string> streamIdLiveName0 = new Dictionary<string, string>(); // Map source streamId to its live source name 

            try
            {
                double pos = 0.0;
                string loopBool = "";
                MItem pgmItem;
                // Get the active scene from m_objMixer
                m_objMixer.ScenesActiveGet(out string sourceSID, out int sourceSIndex, out IMElements sourceElements);
                m_objMixer.StreamsBackgroundGet(out string BGPath, out MItem pBG);
                // Get the active scene from m_objMixerPGM (default scene)
                m_objMixerPGM.ScenesActiveGet(out string pgmSID, out int pgmSIndex, out IMElements pgmElements);

                // Get the foreground element in PGM's active scene (default exist)
                MElement pgmForegroundElement = null;
                if (mElementsTree2.SelectedElement != null)
                {
                    pgmForegroundElement = mElementsTree2.SelectedElement;
                }
                else
                {
                    pgmElements.ElementsGetCount(out int existingCount);
                    for (int i = 0; i < existingCount; i++)
                    {
                        pgmElements.ElementsGetByIndex(i, out MElement element);
                        element.ElementGet(out string eType, out string _);
                        if (eType == "foreground")
                        {
                            pgmForegroundElement = element;
                            break;
                        }
                    }
                }
                if (pgmForegroundElement == null)
                {
                    throw new Exception("PGM foreground element not found.");
                }
                // Automatically select the foreground node in mElementsTree2
                mElementsTree2.SelectedElement = pgmForegroundElement;
                // Find the foreground element in the source scene
                MElement sourceForegroundElement = null;
                sourceElements.ElementsGetCount(out int sourceCount);
                for (int i = 0; i < sourceCount; i++)
                {
                    sourceElements.ElementsGetByIndex(i, out MElement element);
                    element.ElementGet(out string eType, out string _);
                    if (eType == "foreground")
                    {
                        sourceForegroundElement = element;
                        break;
                    }
                }

                // Dictionary to store streamID to file path or live source mappings
                Dictionary<string, (string filePath, bool isLive)> streamInfo = new Dictionary<string, (string, bool)>();

                // Recursively process all child and subchild elements under the source foreground
                if (sourceForegroundElement != null)
                {
                    void ProcessElements(IMElements parentElement, IMElements targetParent)
                    {
                        // count and remove existing elements

                        // Remove all existing elements under the target parent (PGM foreground)
                        ((IMElements)targetParent).ElementsGetCount(out int eCount);
                        for (int k = eCount - 1; k >= 0; k--)
                        {
                            ((IMElements)targetParent).ElementsGetByIndex(k, out MElement existingElement);
                            existingElement.ElementDetach(0.0);
                        }
                        mElementsTree2.UpdateTree(false);

                        parentElement.ElementsGetCount(out int childCount);
                        for (int i = 0; i < childCount; i++)
                        {
                            parentElement.ElementsGetByIndex(i, out MElement childElement);
                            childElement.ElementGet(out string eType, out string eXML);

                            try
                            {
                                // Add the element to the target parent (PGM foreground or its subchildren)
                                MElement newElement;
                                ((IMElements)targetParent).ElementsAdd("", eType, eXML, out newElement, 0.0);

                                //if (eType == "video")
                                //{

                                //string xmlString = eXML.ToString();
                                //// Parse the XML string
                                //XElement root = XElement.Parse(xmlString);
                                //// Find the video element and get the stream_id attribute
                                //string streamId = root.Element("video").Attribute("stream_id").Value;

                                string exml = eXML.ToString();
                                string streamId = Regex.Match(exml, @"stream_id='([^']*)'").Groups[1].Value;

                                if (!string.IsNullOrEmpty(streamId))
                                {
                                    // Collect stream information
                                    m_objMixer.StreamsGetCount(out int streamCount);
                                    for (int j = 0; j < streamCount; j++)
                                    {
                                        m_objMixer.StreamsGetByIndex(j, out string currentStreamId, out MItem streamItem);
                                        if (currentStreamId == streamId && streamItem != null)
                                        {
                                            streamItem.FilePosGet(out pos);
                                            ((IMProps)streamItem).PropsGet("loop", out loopBool);
                                            streamItem.FileNameGet(out string filePath);

                                            if (!string.IsNullOrEmpty(filePath) && !streamInfo.ContainsKey(streamId))
                                            {
                                                streamInfo.Add(streamId, (filePath, filePath.StartsWith("MLive")));
                                            }
                                            break;
                                        }
                                    }
                                }
                                //}

                                // Recursively process child elements
                                ((IMElements)childElement).ElementsGetCount(out int subChildCount);
                                if (subChildCount > 0)
                                {
                                    ProcessElements((IMElements)childElement, (IMElements)newElement);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing element {i}: {ex.Message}");
                            }
                        }
                    }

                    // Start processing from the source foreground to the PGM foreground
                    ProcessElements((IMElements)sourceForegroundElement, (IMElements)pgmForegroundElement);

                    // Add streams to m_objMixerPGM

                    foreach (var stream in streamInfo)
                    {
                        try
                        {
                            // Check if stream already exists in m_objMixerPGM
                            m_objMixerPGM.StreamsGetCount(out int pgmStreamCount);
                            Dictionary<string, string> streamIdMapping = new Dictionary<string, string>(); // Map source streamId to new PGM streamId
                            int liveSourceCounter = 1;
                            bool streamExists = false;
                            for (int j = 0; j < pgmStreamCount; j++)
                            {
                                m_objMixerPGM.StreamsGetByIndex(j, out string existingStreamId, out pgmItem);


                                if (existingStreamId.StartsWith("MLive"))
                                {
                                    string numberPart = existingStreamId.Replace("MLive", "");
                                    if (int.TryParse(numberPart, out int number))
                                    {
                                        liveSourceCounter = Math.Max(liveSourceCounter, number + 1);
                                    }
                                }

                                if (existingStreamId == stream.Key)
                                {
                                    //if you want any existing streams to be added again make streamexist false,
                                    //if set to true existing streams will no be added new position will also not updated
                                    streamExists = true;
                                    break;
                                }
                            }
                            if (!streamExists)
                            {
                                if (stream.Value.isLive)
                                {

                                    string mpSource = $"MLive{liveSourceCounter:D3}";
                                    streamIdMapping.Add(stream.Key, mpSource);
                                    foreach (var item in mMixerList1.streamIdLiveName)
                                    {
                                        if (stream.Key == item.Key)
                                        {
                                            streamIdLiveName0.Add(item.Key, item.Value);
                                            //m_objMixerPGM.StreamsAdd(item.Key, null, "mp://" + item.Value, "", out MItem pLive, 0.0);
                                            m_objMixerPGM.StreamsAdd("stream_100", null, "mp://exMixer" , "live transition=fade duration=2.5", out MItem pLive, 2.0);
                                            ((IMProps)pLive).PropsSet("trans_pos", "0.5");
                                            m_objMixerPGM.StreamsBackgroundSet(null, BGPath, "fade", out MItem TItem, 2.0);
                                        }


                                    }
                                    //if (streamName=)

                                    //m_objMixerPGM.StreamsAdd(stream.Key, null, "", "live", out MItem plive, 0.0);

                                    // m_objMixerPGM.StreamsAdd(stream.Key, null, "live_src", "external_object='false'", out MItem pLive, 0.0);
                                    //if (liveSourceCounter > 1)
                                    //{
                                    //    m_objMixerPGM.StreamsAdd(, null, "mp://" + linkName, "", out MItem pLive, 0.0);
                                    //}
                                    //else { m_objMixerPGM.StreamsAdd(stream.Key, null, "mp://MLive", "", out MItem pLive, 0.0); }

                                    //liveSourceCounter++;
                                }
                                else
                                {

                                    string loopAttribute = loopBool == "true" ? "loop=true" : "";
                                    m_objMixerPGM.StreamsBackgroundSet(null, BGPath, "fade", out MItem TItem, 0.0);
                                    m_objMixerPGM.StreamsAdd(stream.Key, null, "mp://exMixer", loopAttribute, out MItem pFile, 0.0);
                                    pFile.FilePosSet(pos, 1.0);

                                    // Set position on the newly added stream

                                    //     m_objMixerPGM.StreamsAdd(stream.Key, null, stream.Value.filePath, "loop=true", out MItem pFile, 0.0);

                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error adding stream {stream.Key}: {ex.Message}");
                        }
                    }
                }

                // Verify elements were added
                ((IMElements)pgmForegroundElement).ElementsGetCount(out int newChildCount);
                Console.WriteLine($"Number of child elements under PGM foreground: {newChildCount}");

                // Update PGM controls and preview
                mElementsTree2.UpdateTree(true);
                mScenesCombo2.UpdateCombo();
                m_objMixerPGM.PreviewWindowSet("", panel1.Handle.ToInt32());
                m_objMixerPGM.PreviewEnable("", 1, 1);
                m_objMixerPGM.ObjectStart(null);
                mFormatControl1.UpdateFormats_2ch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying scene to PGM: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void KCLeft_ValueChanged(object Sender)
        {
           ((IMProps)mMixerList1.SelectedItem).PropsSet("object::crop", "20%,30%,40%,40%");
            
        }

        private void button27_Click(object sender, EventArgs e)
        {
          //mMixerList1.buttonAddCopy.PerformClick();
            
          
            mElementsTree1.SelectedElement.AttributesStringGet("stream_id", out string sStreamID);
            m_objMixer.StreamsGet(sStreamID, out int sIndex, out MItem psItem);
            psItem.FileNameGet(out string sFileName);
           m_objMixer.StreamsAdd(sStreamID , null,sFileName,"", out MItem pFile, 0.0);
            foreach (ListViewItem item in mMixerList1.listViewFiles.Items)
            {
                if (item.SubItems[0].Text == sStreamID)
                {
                    item.Selected = true;                    
                }
            }
        }

        private void btnCropRefresh_Click(object sender, EventArgs e)
        {
            //((IMProps)mMixerList1.SelectedItem).PropsSet("object::crop", "0%,0%,0%,0%");
        }
    } 
}