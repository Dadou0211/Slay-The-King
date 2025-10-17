using System;
using UnityEngine;

namespace Framework.Tools
{
    public class Randomizer
    {
        private readonly System.Random _random;

        public Randomizer ():this((int)DateTime.Now.Ticks) {}

        public Randomizer(int seed)
        {
            _random = new System.Random(seed);
        }

        public Vector2 Random2dDirection(float maxAngle = Mathf.PI * 2f)
        {
            float angle = Range(0f, maxAngle);
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        }

        public Vector3 Random3dDirection()
        {
            float x = Range(-1f, 1f);
            float y = Range(-1f, 1f);
            float z = Range(-1f, 1f);
            Vector3 randomizedDirection = new(x, y, z);
            randomizedDirection.Normalize();
            return randomizedDirection;
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }

        public float Range(float minInclusive, float maxInclusive)
        {
            return minInclusive + ((float)_random.NextDouble()) * (maxInclusive - minInclusive) ;
        }

        public Quaternion Rotation()
        {
            float x = Range(0f, 360f);
            float y = Range(0f, 360f);
            float z = Range(0f, 360f);
            return Quaternion.Euler(x, y, z);
        }

    }
}