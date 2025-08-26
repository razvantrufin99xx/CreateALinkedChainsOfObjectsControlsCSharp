/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 8/26/2025
 * Time: 8:12 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ShapesConnectN8n
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		public conexiuniDB c = new conexiuniDB();
		public int counter = 0;
		public int localcounter = 1;
		public Random r = new Random(50);
		
		public Graphics g;
		public Font f;
		public Pen p = new Pen(Color.Black);
		public Brush b = new SolidBrush(Color.Black);
		
		public void addNewConexion(int pnr)
		{
			c.addNewPairStepbyStep(pnr,localcounter);
			localcounter++;
			if(localcounter>2){localcounter=1;}
		}
		public List<ctrlShape>cs = new List<ctrlShape>();
		public void createNewControlShape()
		{
			
			cs.Add(new ctrlShape());
			cs[counter].setnr(counter);
			cs[counter].setlabel();
			counter++;
		}
		public void drawLines()
		{
			Text = c.pairs.Count.ToString();
			for(int i = 0 ; i < c.pairs.Count-2 ; i++)
			{
				g.DrawLine(p,cs[c.pairs[i].a].Left,cs[c.pairs[i].a].Top,cs[c.pairs[i].b].Left,cs[c.pairs[i].b].Top);
			}
		}
		public void _creation()
		{
		for(int i = 0 ; i < 10 ; i++)
			{
				createNewControlShape();
				
				cs[i].Left = r.Next(25,250);

				cs[i].Top = r.Next(150,575);
				cs[i].Width = 25;
				cs[i].Height = 25;
				cs[i].BackColor = Color.Red;
				this.Controls.Add(cs[i]);
				cs[i].Visible = true;
				Text = i.ToString();
			}
		this.g.Clear(this.BackColor);
		drawLines();
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			
			g = this.CreateGraphics();
			f = this.Font;
			this.Controls.Add(c);
		}
		void Button1Click(object sender, EventArgs e)
		{
			_creation();
		}
		void Button2Click(object sender, EventArgs e)
		{
			c.drawLines();
			//drawLines();
		}
		
	}
}
