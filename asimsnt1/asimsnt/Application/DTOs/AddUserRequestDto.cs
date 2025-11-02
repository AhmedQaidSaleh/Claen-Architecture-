namespace asimnt.Application.DTOs
{
    public sealed class AddUserRequestDto
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public bool IsValid()
        {
            if (string.IsNullOrEmpty(Name))
            {
                return false;
            }

            if (string.IsNullOrEmpty(Email))
            {
                return false;
            }

            return true;
        }
    }
    public sealed class UpdateUserRequestDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public bool IsValid()
        {
            if (Id <= 0)
            {
                return false;
            }
            if (string.IsNullOrEmpty(Name))
            {
                return false;
            }
            if (string.IsNullOrEmpty(Email))
            {
                return false;
            }
            return true;
        }
    }

}
