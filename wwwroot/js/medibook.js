// ── DARK MODE ──────────────────────────────────────
function setDarkMode(enable) {
    document.body.classList.toggle('dark-mode', enable);
    localStorage.setItem('darkMode', enable);
}

// שמור העדפה בין טעינות
if (localStorage.getItem('darkMode') === 'true') {
    document.body.classList.add('dark-mode');
}

// ── PRINT APPOINTMENT ──────────────────────────────
function printAppointment(doctorName, specialty, date, time, patientName, patientId) {
    const win = window.open('', '_blank', 'width=600,height=500');
    win.document.write(`
        <!DOCTYPE html>
        <html dir="rtl" lang="he">
        <head>
            <meta charset="utf-8">
            <title>אישור תור – MediBook</title>
            <style>
                body { font-family: Arial, sans-serif; padding: 40px; color: #1e293b; direction: rtl; }
                .header { text-align: center; border-bottom: 3px solid #3b82f6; padding-bottom: 20px; margin-bottom: 30px; }
                .logo { font-size: 28px; font-weight: 900; color: #1e40af; }
                .logo span { color: #3b82f6; }
                h2 { color: #059669; margin: 10px 0; }
                .row { display: flex; justify-content: space-between; padding: 12px 0; border-bottom: 1px solid #e2e8f0; font-size: 15px; }
                .label { color: #64748b; font-weight: 600; }
                .value { font-weight: 700; }
                .footer { margin-top: 30px; text-align: center; font-size: 13px; color: #94a3b8; }
                @media print { button { display: none; } }
            </style>
        </head>
        <body>
            <div class="header">
                <div class="logo">Medi<span>Book</span></div>
                <h2>✓ אישור קביעת תור</h2>
            </div>
            <div class="row"><span class="label">שם מטופל</span><span class="value">${patientName || '-'}</span></div>
            <div class="row"><span class="label">תעודת זהות</span><span class="value">${patientId || '-'}</span></div>
            <div class="row"><span class="label">רופא</span><span class="value">${doctorName}</span></div>
            <div class="row"><span class="label">התמחות</span><span class="value">${specialty}</span></div>
            <div class="row"><span class="label">תאריך</span><span class="value">${date}</span></div>
            <div class="row"><span class="label">שעה</span><span class="value">${time}</span></div>
            <div class="footer">
                <p>אנא הגע 10 דקות לפני מועד התור</p>
                <p>MediBook – מערכת זימון תורים דיגיטלית</p>
            </div>
            <br>
            <button onclick="window.print()" style="background:#3b82f6;color:white;border:none;padding:10px 24px;border-radius:8px;font-size:15px;cursor:pointer;margin-top:10px;">
                🖨️ הדפס
            </button>
        </body>
        </html>
    `);
    win.document.close();
}

// ── RENDER CHARTS ──────────────────────────────────
function renderMediCharts(mLabels, mData, dLabels, dData, sLabels, sData) {
    ['chartMonthly','chartDept','chartStatus'].forEach(id => {
        const c = Chart.getChart(id);
        if (c) c.destroy();
    });

    new Chart(document.getElementById('chartMonthly'), {
        type: 'bar',
        data: {
            labels: mLabels,
            datasets: [{ label: 'תורים', data: mData,
                backgroundColor: 'rgba(59,130,246,0.7)', borderRadius: 6 }]
        },
        options: { plugins: { legend: { display: false } }, scales: { y: { beginAtZero: true } } }
    });

    new Chart(document.getElementById('chartDept'), {
        type: 'doughnut',
        data: {
            labels: dLabels,
            datasets: [{ data: dData,
                backgroundColor: ['#3b82f6','#10b981','#f59e0b','#ef4444','#6366f1','#ec4899'] }]
        },
        options: { plugins: { legend: { position: 'bottom' } } }
    });

    new Chart(document.getElementById('chartStatus'), {
        type: 'pie',
        data: {
            labels: sLabels,
            datasets: [{ data: sData,
                backgroundColor: ['#10b981','#f59e0b','#ef4444'] }]
        },
        options: { plugins: { legend: { position: 'bottom' } } }
    });
}
