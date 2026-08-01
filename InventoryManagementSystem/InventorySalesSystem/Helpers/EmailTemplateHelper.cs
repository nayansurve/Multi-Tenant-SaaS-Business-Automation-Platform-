namespace InventorySalesSystem.Helpers
{
    public class EmailTemplateHelper
    {
        public static string ShopRegistrationTemplate(string shopName, string ownerName, string email)
        {
            return $@"
                    Hello Admin,

                    A new shop registration request has been submitted and is awaiting your review.

                    ----------------------------------------
                    Shop Name : {shopName}
                    Owner Name: {ownerName}
                    Email     : {email}
                    ----------------------------------------

                    Please log in to the admin panel to approve or reject this request.

                    Regards,  
                    Inventory Management System  
                    (no-reply email)
                    ";
        }

        public static string ShopApprovedTemplate(string ownerName, string shopName)
        {
            return $@"
                Dear {ownerName},

                We are pleased to inform you that your shop registration has been successfully approved. 🎉

                ----------------------------------------
                Shop Name: {shopName}
                ----------------------------------------

                You can now log in to your account and start managing your products, sales, and analytics through our platform.

                If you require any assistance, please feel free to contact our support team.

                Thank you for choosing our platform.

                Warm regards,  
                Inventory Management Team  
                (no-reply email)
                ";
        }

        public static string ShopRejectedTemplate(string ownerName, string shopName)
        {
            return $@"
                Dear {ownerName},

                Thank you for registering your shop with us.

                After careful review, we regret to inform you that your shop registration has not been approved at this time.

                ----------------------------------------
                Shop Name: {shopName}
                ----------------------------------------

                This decision may be due to incomplete or invalid information provided during registration.

                You are welcome to review your details and reapply.

                If you need assistance, please contact our support team.

                Warm regards,  
                Inventory Management Team  
                (no-reply email)
                ";
        }
    }
}

