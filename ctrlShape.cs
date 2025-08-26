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

namespace ShapesConnectN8n
{
	/// <summary>
	/// Description of ctrlShape.
	/// </summary>
	public partial class ctrlShape : UserControl
	{
		public ctrlShape()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		public int nr=0;
		public MainForm f;
		public void setnr(int n)
		{
			this.nr = n;
		}
		void CtrlShapeLoad(object sender, EventArgs e)
		{
			try{
				f = (MainForm)this.Parent;
			}
				catch{};
				
		}
		public void setlabel()
		{
			this.label1.Text = nr.ToString();
		}
		void CtrlShapeClick(object sender, EventArgs e)
		{
			f.addNewConexion(nr);
			f.c.drawLines();
			this.BackColor = Color.Black;
		}
	}
}
