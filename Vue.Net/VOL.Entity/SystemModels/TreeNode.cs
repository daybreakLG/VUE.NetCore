using System;
using System.Collections.Generic;
using System.Text;

namespace VOL.Entity.SystemModels
{
    public class TreeNode
    {
        public int Id { get; set; }

        public int ParentId { get; set; }

        public string Name { get; set; }

        public int Level { get; set; }

        public string Path { get; set; }

        public IEnumerable<TreeNode> Children { get; set; }

    }
}
