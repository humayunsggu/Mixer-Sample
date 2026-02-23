using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MPLATFORMLib;

namespace MMixer_ControlTest
{
    public partial class FormMScene : Form
    {
        public IMScene m_pScene;
        string m_strLastAdd;
        string m_strLastUpdate;

        public FormMScene()
        {
            InitializeComponent();
        }

        private void FormConfig_Load(object sender, EventArgs e)
        {
            mScenesControl.UpdateControl(m_pScene);
            mScenesControl.OnSceneChange += new EventHandler(mScenesControl_OnSceneChange);

            FillItems("", false);
        }

        void mScenesControl_OnSceneChange(object sender, EventArgs e)
        {
            FillItems("", false);
        }

        void FillItems( string strParent, bool bNoRecurse )
        {
            if (strParent == "")
            {
                comboItems.Items.Clear();
                comboItems.Items.Add("<Whole Scene>");

                comboParents.Items.Clear();
                comboParents.Items.Add("<Whole Scene>");
            }

            int nItems = 0;
            m_pScene.SceneGetCount( strParent, out nItems );
            for (int i = 0; i < nItems; i++)
            {
                int nAttr = 0;
                string strItemID;
                m_pScene.SceneGetByIndex(strParent, i, out nAttr, out strItemID);
                if (nAttr == 0 )
                {
                    comboItems.Items.Add(strItemID);
                    comboParents.Items.Add(strItemID);

                    // Not expand text, for view show only one level
                    if (strItemID.IndexOf("text") < 0 && strItemID.IndexOf("roll") < 0 && strItemID.IndexOf("crawl") < 0 && bNoRecurse == false)
                        FillItems(strItemID, strItemID.IndexOf("view") >= 0 ? true : bNoRecurse );
                }
            }

            if (strParent == "")
            {
                comboItems.SelectedIndex = 0;
                comboParents.SelectedIndex = 0;
            }
        }

        void FillAttributes()
        {
            comboAttr.Items.Clear();
            comboAttr.Items.Add("<All>");

            if (comboItems.SelectedIndex > 0)
            {
                int nItems = 0;
                m_pScene.SceneGetCount(comboItems.SelectedItem.ToString(), out nItems);
                for (int i = 0; i < nItems; i++)
                {
                    int nAttr = 0;
                    string strItemID;
                    m_pScene.SceneGetByIndex(comboItems.SelectedItem.ToString(), i, out nAttr, out strItemID);
                    if (nAttr > 0)
                    {
                        comboAttr.Items.Add(strItemID);
                    }
                }
            }

            comboAttr.SelectedIndex = 0;
        }

        private void FormMScene_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        private void comboItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillAttributes();

            m_pScene.SceneRemove("highlight_item", 0);

            if (checkBoxHiLight.Checked && comboItems.SelectedIndex > 0 )
            {
                m_pScene.SceneSet("", "highlight_item", comboItems.SelectedItem.ToString(), 0);
            }

            string strXML;
            IMSceneItem pItem;
            if (comboItems.SelectedIndex == 0 )
                m_pScene.SceneGet("", "", out strXML, out pItem);
            else
                m_pScene.SceneGet(comboItems.SelectedItem.ToString(), "", out strXML, out pItem);

            textBoxXML.Text = strXML;
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string strItemID = comboItems.SelectedItem.ToString();

            if (comboItems.SelectedIndex != 0 && comboAttr.SelectedIndex != 0)
                m_pScene.SceneSet(strItemID, comboAttr.Text, textBoxXML.Text, (double)numericMsec.Value / 1000);
            else if (comboItems.SelectedIndex == 0)
                m_pScene.SceneSet("", "", textBoxXML.Text, (double)numericMsec.Value / 1000);
            else
                m_pScene.SceneSet(strItemID, "", textBoxXML.Text, (double)numericMsec.Value / 1000);

            // For update value
            if (comboAttr.SelectedIndex > 0)
                comboAttr_SelectedIndexChanged(sender, e);
            else
            {
                FillItems("", false);
                comboItems.SelectedIndex = comboItems.FindStringExact(strItemID);
            }
        }

     

        private void comboAttr_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strXML;
            IMSceneItem pItem;
            if (comboItems.SelectedIndex != 0 && comboAttr.SelectedIndex > 0 )
                m_pScene.SceneGet(comboItems.SelectedItem.ToString(), comboAttr.SelectedItem.ToString(), out strXML, out pItem);
            else if (comboItems.SelectedIndex == 0)
                m_pScene.SceneGet("", "", out strXML, out pItem);
            else
                m_pScene.SceneGet(comboItems.SelectedItem.ToString(), "", out strXML, out pItem);

            textBoxXML.Text = strXML;
        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string strItemID = textBoxNewID.Text;
            string strParentID = comboParents.SelectedItem.ToString();
            IMSceneItem pItem;
            m_pScene.SceneAdd(strParentID, textBoxAddXML.Text, 0, ref strItemID, out pItem);

            FillItems("", false);
            comboItems.SelectedIndex = comboItems.FindStringExact( strParentID );
            comboParents.SelectedIndex = comboParents.FindStringExact(strParentID);
        }

       

        private void comboParents_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboItems.SelectedIndex = comboParents.SelectedIndex;
        }

        private void buttonInvoke_Click(object sender, EventArgs e)
        {
            if (comboItems.SelectedIndex != 0)
                m_pScene.SceneInvoke(comboParents.SelectedItem.ToString(), textBoxAddXML.Text, (double)numericMsecInvoke.Value / 1000.0 );
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            int nIndex = comboItems.SelectedIndex;
            if (comboItems.SelectedIndex != 0)
                m_pScene.SceneRemove(comboItems.SelectedItem.ToString(), 0 );

            FillItems("", false);
            comboItems.SelectedIndex = nIndex - 1;
        }

        private void checkBoxHiLight_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxHiLight.Checked)
            {
                m_pScene.SceneSet("", "highlight_item", comboItems.SelectedItem.ToString(), 0);
            }
            else
            {
                m_pScene.SceneSet("", "highlight_item", "", 0);
            }
        }

      
    }
}