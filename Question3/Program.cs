int Add(int a, int b) { return a + b; }

// --- BIÊN DỊCH THÀNH IL (khi build) ---
// ldarg.1
// ldarg.2
// add
// ret

// --- BIÊN DỊCH THÀNH NATIVE (bởi JIT khi chạy) ---
// mov eax, ecx
// add eax, edx
// ret