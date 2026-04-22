function getAntiForgeryToken() {
    const input = document.querySelector('input[name="__RequestVerificationToken"]');
    return input ? input.value : '';
}

function setupAddToCart() {
    document.querySelectorAll('.add-to-cart').forEach(btn => {
        btn.addEventListener('click', async function () {
            const productId = this.dataset.productId;
            try {
                const response = await fetch('/Cart/AddToCart', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
                        'RequestVerificationToken': getAntiForgeryToken()
                    },
                    body: `productId=${encodeURIComponent(productId)}&__RequestVerificationToken=${encodeURIComponent(getAntiForgeryToken())}`
                });

                if (response.status === 401) {
                    window.location.href = '/Account/Login';
                    return;
                }

                const result = await response.json();
                if (result.success) {
                    const cartCount = document.getElementById('cart-count');
                    if (cartCount) cartCount.innerText = result.count;
                    alert(result.message);
                } else {
                    alert(result.message || 'Không thể thêm vào giỏ hàng.');
                }
            } catch {
                alert('Đã xảy ra lỗi khi thêm vào giỏ hàng.');
            }
        });
    });
}
