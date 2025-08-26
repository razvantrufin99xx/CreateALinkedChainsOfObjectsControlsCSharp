/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 8/26/2025
 * Time: 8:14 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ShapesConnectN8n
{
	/// <summary>
	/// Description of conexiuniDB.
	/// </summary>
	public partial class conexiuniDB : UserControl
	{
		public conexiuniDB()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		public List<pair> pairs = new List<pair>();
		public int selectedpair = 0;
		public MainForm f;
		public void addNewPair(pair x)
		{
			pairs.Add(x);
		}
		public void addNewPair(int pa ,int pb)
		{
			pairs.Add(new pair(pa,pb));
		}
		public void addNewPairStepbyStep(int pnr, int i)
		{
			int nrofpairs = pairs.Count;
			
			if(i==1){
				pairs.Add(new pair());
				selectedpair = nrofpairs;
				pairs[selectedpair].a = pnr;
			}
			else if(i==2)
			{
				pairs[selectedpair].b = pnr;
			}
		}
		
		public void drawLines()
		{
			try{
			for(int i = 0 ; i < pairs.Count ; i++)
			{
			
				f.g.DrawLine(f.p,f.cs[pairs[i].a].Left,f.cs[pairs[i].a].Top,f.cs[pairs[i].b].Left,f.cs[pairs[i].b].Top);
			}
			}catch{};
		}
		void ConexiuniDBLoad(object sender, EventArgs e)
		{
			
			try{
				f = (MainForm)this.Parent;
			}
				catch{};
				this.Visible = false;
		}
	}
}
