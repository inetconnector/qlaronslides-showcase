#include <stdio.h>
#include "vrelonslides.h"

int main(void) {
    CsBytes pptx = vrelonslides_create_demo_pptx();
    if (pptx.ptr && pptx.len > 0) {
        CsBytes pdfua = vrelonslides_render_pdf(pptx.ptr, pptx.len, 2, 3); /* 2=PDF/UA-1, 3=Handout 4-up */
        char* svg = vrelonslides_render_slide_svg(pptx.ptr, pptx.len, 0);
        printf("VrelonSlides PPTX (%zu B) -> PDF/UA-1 4-Up Handout (%zu B)\n", pptx.len, pdfua.len);
        if (svg) { vrelonslides_free_str(svg); }
        vrelonslides_free_bytes(pdfua);
        vrelonslides_free_bytes(pptx);
    }
    return 0;
}
