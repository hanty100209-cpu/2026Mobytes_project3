using System;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest
{
    [CreateAssetMenu(fileName = "Category_", menuName = "Category")]
    public class Category : ScriptableObject, IEquatable<Category>
    {
        [SerializeField] private string codeName;
        [SerializeField] private string displayName;

        public string CodeName => codeName;
        public string DisplayName => displayName;

        #region Operator

        public bool Equals(Category other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (GetType() != other.GetType()) return false;

            return codeName == other.CodeName;
        }

        public override int GetHashCode()
        {
            return (CodeName, DisplayName).GetHashCode();
        }

        public override bool Equals(object other)
        {
            return base.Equals(other);
        }

        public static bool operator ==(Category lhs, string rhs)
        {
            if (lhs is null)
                return ReferenceEquals(rhs, null);
            return lhs.CodeName == rhs || lhs.DisplayName == rhs;
        }

        public static bool operator !=(Category lhs, string rhs)
        {
            return !(lhs == rhs);
        }

        // category.CodeName == "Kill" X
        // category == "Kill:

        #endregion
    }
}