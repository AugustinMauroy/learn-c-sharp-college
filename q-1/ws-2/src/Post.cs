using System.Text;

namespace Atelier2
{
    public class Post
    {
        private const int INC_LIKEDBY_SIZE = 3;

        private User author;
        private string content;
        private DateTime date;
        private User[] likedBy;
        private int likeCount;

        public Post(User author, string content, DateTime date)
        {
            this.author = author;
            this.content = content;
            this.date = date;

            this.likedBy = new User[INC_LIKEDBY_SIZE];
            this.likeCount = 0;

            this.author.AddPost(content);
        }

        public Post(User author, string content)
            : this(author, content, DateTime.Now)
        {
        }

        public void AddLike(User user)
        {
            if (Array.IndexOf(likedBy, user) == -1)
            {
                if (likeCount == likedBy.Length)
                    Array.Resize(ref likedBy, likedBy.Length + INC_LIKEDBY_SIZE);

                likedBy[likeCount] = user;
                likeCount++;
            }
        }

        public void AddLike(params User[] users)
        {
            int newLikes = 0;
            foreach (User user in users)
            {
                if (Array.IndexOf(likedBy, user) == -1)
                    newLikes++;
            }

            int needed = likeCount + newLikes;
            if (needed > likedBy.Length)
            {
                int newSize = likedBy.Length;
                while (newSize < needed)
                    newSize += INC_LIKEDBY_SIZE;

                Array.Resize(ref likedBy, newSize);
            }

            foreach (User user in users)
            {
                if (Array.IndexOf(likedBy, user) == -1)
                {
                    likedBy[likeCount] = user;
                    likeCount++;
                }
            }
        }

        public void RemoveLike(User user)
        {
            int index = Array.IndexOf(likedBy, user);

            if (index != -1)
            {
                Array.Copy(likedBy, index + 1, likedBy, index, likeCount - index - 1);

                likeCount--;
                likedBy[likeCount] = null;
            }
        }

        public override string ToString()
        {
            string authorLogin = this.author.GetLogin();
            string separator = new string('-', authorLogin.Length);
            string likeWord = likeCount == 1 ? "Like" : "Likes";

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < likeCount; i++)
            {
                if (i > 0)
                    sb.Append(", ");
                sb.Append(likedBy[i].GetLogin());
            }

            string likesList = likeCount > 0 ? $" ({sb})" : "";

            return $"{authorLogin} at {date.ToLocalTime()}\n{separator}\n{content}\n{likeCount} {likeWord}{likesList}";
        }
    }
}
