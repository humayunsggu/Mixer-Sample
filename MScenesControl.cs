using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MPLATFORMLib;

namespace MMixer_ControlTest
{
    public partial class MScenesControl : UserControl
    {
        IMScenes m_pScenes;

        public event EventHandler OnSceneChange;

        public MScenesControl()
        {
            InitializeComponent();
        }

        public void UpdateControl(Object pObject)
        {
            try
            {
                m_pScenes = (IMScenes)pObject;

                FillScenes();
            }
            catch (System.Exception) { }
        }

        void FillScenes()
        {
            comboBoxScenes.Items.Clear();

            string strName;
            IMScene pScene;

            int nCount = 0;
            m_pScenes.ScenesGetCount(out nCount);
            for (int i = 0; i < nCount; i++)
            {
                
                m_pScenes.ScenesGetByIndex(i, out strName, out pScene);

                comboBoxScenes.Items.Add(strName);
            }

            int nScene;
            m_pScenes.ScenesActiveGet(out strName, out nScene, out pScene);

            comboBoxScenes.SelectedIndex = comboBoxScenes.FindStringExact(strName);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string strName = textBoxName.Text;
                IMScene pScene;
                m_pScenes.ScenesAdd("", ref strName, out pScene);

                FillScenes();
            }
            catch (Exception) { }
        }

        private void comboBoxScenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                m_pScenes.ScenesActiveSet(comboBoxScenes.SelectedItem.ToString(), checkBoxReset.Checked ? "reset=true" : "" );
                OnSceneChange(this, null );
            }
            catch (System.Exception) { }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            try
            {
                m_pScenes.ScenesRemove(comboBoxScenes.SelectedItem.ToString());

                FillScenes();
            }
            catch (System.Exception) { }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog fileDialog = new OpenFileDialog();
                if (fileDialog.ShowDialog(this) == DialogResult.OK)
                {
                    ((IMPersist)m_pScenes).PersistLoad("", fileDialog.FileName, "");

                    FillScenes();
                }
            }
            catch (System.Exception) { }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog fileDialog = new SaveFileDialog();
                if (fileDialog.ShowDialog(this) == DialogResult.OK)
                {
                    // Not working yet
                    ((IMPersist)m_pScenes).PersistSaveToFile("scene::" + comboBoxScenes.SelectedItem.ToString(), fileDialog.FileName, "separate-files=true");
                }
            }
            catch (System.Exception) { }

            
        }

        private void buttonSaveAll_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog fileDialog = new SaveFileDialog();
                if (fileDialog.ShowDialog(this) == DialogResult.OK)
                {
                    ((IMPersist)m_pScenes).PersistSaveToFile("", fileDialog.FileName, "separate-files=true");
                }
            }
            catch (System.Exception) { }
        }

        private void buttonAddCopy_Click(object sender, EventArgs e)
        {
            try
            {
                string strName = textBoxName.Text;
                IMScene pScene;
                m_pScenes.ScenesAdd("copy_active='true'", ref strName, out pScene);

                FillScenes();
            }
            catch (Exception) { }
        }
    }
}
