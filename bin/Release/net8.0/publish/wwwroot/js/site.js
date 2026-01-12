
document.querySelectorAll('.send-whatsapp-btn').forEach(btn => {
    btn.addEventListener('click', function () {
        const phone = btn.getAttribute('data-phone');           // الرقم الثابت
        const description = btn.getAttribute('data-description');
        const imageUrl = btn.getAttribute('data-image');


        // الرسالة مع رابط الصورة
        const message = `مرحبا انا اسمي ${userName} هل يمكنني الحصول علي المزيد من المعلومات!  `;
        const url = `https://wa.me/${phone}?text=${encodeURIComponent(message)}`;

        window.open(url, '_blank');                             // يفتح WhatsApp
    });
});
