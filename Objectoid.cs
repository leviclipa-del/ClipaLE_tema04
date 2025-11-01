using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using OpenTK.Mathematics;
using System.Drawing;
using System.Security.Policy;


namespace ConsoleAppp
{
     class Objectoid
    {
        private bool visibility;
        private bool isGravityBound;
        private Color colour;
        private List<Vector3> coordlist;
        private Randomizer rando;

        private const int GRAVITY_OFFSET = 1;


        public Objectoid(bool isGravityBound)
        {
            rando = new Randomizer();
            visibility = true;
            isGravityBound = gravity_status;
            colour = rando.RandomColor();
            coordlist = new List<Vector3>();

            int size_offset = rando.RandomInt(3, 7);
            int height_offset = rando.RandomInt(40, 60);
            int radial_offset = rando.RandomInt(5, 15);

            coordlist.Add(new Vector3(0 * size_offset.offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordlist.Add(new Vector3(0 * size_offset.offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordlist.Add(new Vector3(1 * size_offset.offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordlist.Add(new Vector3(1 * size_offset.offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordlist.Add(new Vector3(1 * size_offset.offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordlist.Add(new Vector3(1 * size_offset.offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordlist.Add(new Vector3(0 * size_offset.offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordlist.Add(new Vector3(0 * size_offset.offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordlist.Add(new Vector3(0 * size_offset.offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordlist.Add(new Vector3(0 * size_offset.offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));

        }

        private void Draw()
        {

            if (visibility)
            {
                GL.Color3(colour);
                GL.Begin(PrimitiveType.QuadStrip);
                foreach (Vector3 v in coordlist)
                {
                    GL.Vertex3(v);
                }
                GL.End();
            }
        }

        public void UpdatePosition(bool gravity_status)
        {
            if (visibility && gravity_status && !GroundCollisionDetected())
            {
                {
                    for (int i = 0; i < coordlist.Count; i++)
                    {
                        coordlist[i] = new Vector3(coordlist[i].X, coordlist[i].Y - GRAVITY_OFFSET, coordlist[i].Z);
                    }
                }
            }
        }

        private bool GroundCollisionDetected()
        {
            foreach (Vector3 v in coordlist)
            {
                if (v.Y <= 0)
                {
                    return true;
                }
            }
            return false;
        }

        public void ToggleVisibility()
        {
            visibility = !visibility;
        }

        public void ToggleGravity()
        {
            isGravityBound = !isGravityBound;
        }

        public void SetGravity()
        {
            isGravityBound = true;
        }

        public void UnsetGravity()
        {
            isGravityBound = false;
        }

    }
}



