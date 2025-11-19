using OpenTK.Mathematics;

namespace FluidEngine;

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

        public static double Wspiky(double r, double h)
        {
            if (r < 0 || r > h)
            {
                return 0;
            }

            return (15 / (Math.PI * Math.Pow(h, 6))) * Math.Pow(h - r, 3);
        }

        // Wviscosity(r, h) = (15 / (2 * pi * h^3)) * (-r^3 / (2 * h^3) + r^2 / h^2 + h / (2 * r) - 1), if 0 <= r <= h, else 0
        // Note: The paper provides a Laplacian for Wviscosity, not the kernel itself.
        // The given kernel in the paper has a typo or is incomplete for r=0.
        // Assuming the provided Laplacian is the primary intended aspect.
        // However, the request is for the *function*, so I will provide the direct translation
        // of the function as written, with a note about the potential issue.
        // A common definition for a viscosity kernel might involve (h-r)^3.
        // For this direct translation, r cannot be 0 in the h/(2*r) term.
        // The paper states: ∇2W (r, h) = 45 / (pi * h^6) * (h − r)
        // If the actual kernel is needed, it would typically be integrated from its Laplacian,
        // or a different kernel entirely.
        public static double Wviscosity(double r, double h)
        {
            if (r < 0 || r > h)
            {
                return 0;
            }
            // Special handling for r=0 to avoid division by zero, though mathematically
            // the kernel itself might not be defined or the formula might be simplified.
            // Assuming r will not be exactly 0 for practical use given the context of SPH.
            // If r is very close to zero, this might become unstable.
            if (r == 0)
            {
                // The paper's formula for Wviscosity has a 1/r term, which means
                // Wviscosity(0, h) is undefined as written.
                // In typical SPH kernels, W(0) is a finite value.
                // For now, returning 0 for r=0 as a placeholder, but this needs
                // careful consideration in a full implementation based on the paper's intent.
                return 0;
            }

            double term1 = -Math.Pow(r, 3) / (2 * Math.Pow(h, 3));
            double term2 = Math.Pow(r, 2) / Math.Pow(h, 2);
            double term3 = h / (2 * r);
            return (15 / (2 * Math.PI * Math.Pow(h, 3))) * (term1 + term2 + term3 - 1);
        }

        public static Vector2 Grad_W_Poly6(Vector2 rVec, float h)
        {
            float rSquared = rVec.LengthSquared;
            float h2 = h * h;
            if (rSquared >= h2 || rSquared == 0) return Vector2.Zero; // Avoid division by zero

            float r = MathF.Sqrt(rSquared);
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