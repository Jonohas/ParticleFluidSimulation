using OpenTK.Mathematics;

namespace FluidEngine.Simulation;

public static class SmoothingKernels
{
        // W_poly6(r, h) (Eqn. 20) - Used for density, color field (surface normal)
        public static double W_Poly6(float r, float h)
        {
            if (r < 0 || r > h)
            {
                return 0;
            }

            double h2 = h * h;
            double r2 = r * r;
            return (315 / (64 * Math.PI * Math.Pow(h, 9))) * Math.Pow(h2 - r2, 3);
        }

        public static Vector2 Grad_W_Poly6(Vector2 rVec, float h)
        {
            float rSquared = rVec.LengthSquared;
            float h2 = h * h;
            if (rSquared >= h2 || rSquared == 0) return Vector2.Zero; // Avoid division by zero

            float h9 = h2 * h2 * h2 * h2  * h; // See W_Poly6 comment
            float val = h2 - rSquared;
            float scalar = (-945.0f / (32.0f * MathF.PI * h9)) * (val * val); // Derivative of val^3 is 3*val^2 * -2r
            return scalar * rVec; // Gradient points along rVec
        }

        public static float Laplacian_W_Poly6(float rSquared, float h)
        {
            float h2 = h * h;
            if (rSquared >= h2) return 0.0f;

            float r = MathF.Sqrt(rSquared);
            float h9 = h2 * h2 * h2 * h2 * h; // See W_Poly6 comment
            float val = h2 - rSquared;
            float term1 = (-945.0f / (32.0f * MathF.PI * h9)) * (val * val); // From gradient
            float term2 = (4.0f * (h2 - rSquared)) * (h2 - rSquared) * 2.0f; // Second derivative

            // A more direct way to calculate the Laplacian:
            return (945.0f / (32.0f * MathF.PI * h9)) * (h2 - rSquared) * (7.0f * rSquared - 3.0f * h2);
        }

        // W_spiky(r, h) (Eqn. 21) - Used for pressure force gradient
        public static Vector2 GradientWspiky(Vector2 r_vec, float h)
        {
            float r = r_vec.Length;
            if (r < 0.0001f || r > h) // Add a small epsilon to avoid division by zero
            {
                return Vector2.Zero;
            }

            double h_pow6 = Math.Pow(h, 6);
            double scalar = -(45.0 / (Math.PI * h_pow6)) * Math.Pow(h - r, 2);

            return r_vec * (float)(scalar / r);
        }

        // W_viscosity(r, h) (Eqn. 22) - Used for viscosity force Laplacian
        public static float Laplacian_W_Viscosity(float r, float h)
        {
            if (r < 0 || r > h)
            {
                return 0;
            }

            double h_pow6 = Math.Pow(h, 6);
            return (float)((45.0 / (Math.PI * h_pow6)) * (h - r));
        }
}