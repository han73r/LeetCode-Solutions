public class UnionFind {
    private int[] parent;

    public UnionFind(int n) {
        parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }
    }

    public int Find(int i) {
        if (parent[i] == i) return i;
        return parent[i] = Find(parent[i]);
    }

    public void Unite(int i, int j) {
        int rootI = Find(i);
        int rootJ = Find(j);
        if (rootI != rootJ) {
            parent[rootI] = rootJ;
        }
    }
}

public class Solution {
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        UnionFind uf = new UnionFind(n);
        bool[] result = new bool[requests.Length];

        for (int i = 0; i < requests.Length; i++) {
            int rootU = uf.Find(requests[i][0]);
            int rootV = uf.Find(requests[i][1]);

            if (rootU == rootV) {
                result[i] = true;
                continue;
            }

            bool canConnect = true;
            foreach (var res in restrictions) {
                int rootX = uf.Find(res[0]);
                int rootY = uf.Find(res[1]);
                if ((rootU == rootX && rootV == rootY) || (rootU == rootY && rootV == rootX)) {
                    canConnect = false;
                    break;
                }
            }

            if (canConnect) {
                uf.Unite(rootU, rootV);
                result[i] = true;
            } else {
                result[i] = false;
            }
        }

        return result;
    }
}
