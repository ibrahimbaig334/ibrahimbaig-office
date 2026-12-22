const fs = require("node:fs");
const path = require("node:path");
const { Document, Paragraph, TextRun, Packer, Footer, PageNumber, AlignmentType, BorderStyle } = require("docx");
const Excel = require("exceljs");
const Slides = require("pptxgenjs");
const out = path.resolve(__dirname, "../Suite/Templates");
fs.mkdirSync(out,{recursive:true});

async function document(name, kicker, intro, sections) {
  const run=(text,size,color,bold=false)=>new TextRun({text,font:"Calibri",size,color,bold});
  const p=(children,before,after,opts={})=>new Paragraph({spacing:{before,after,line:288},children,...opts});
  const line={bottom:{color:"AAC8EE",style:BorderStyle.SINGLE,size:10,space:10}};
  const doc = new Document({creator:"Ibrahim Baig Office",title:name,sections:[{
    properties:{page:{margin:{left:1320,right:1320,top:1260,bottom:1260}}},
    footers:{default:new Footer({children:[p([run(name+"     /     ",18,"59677F"),new TextRun({children:[PageNumber.CURRENT],size:18,color:"2856AB"})],0,0,{alignment:AlignmentType.RIGHT})]})},
    children:[
      p([run(kicker.toUpperCase(),20,"235AC3",true)],0,120),
      p([run(name,72,"142E53",true)],0,240,{border:line}),
      p([run(intro,26,"445774")],150,300),
      ...sections.flatMap(([title,body])=>[p([run(title,32,"1F52A4",true)],180,60,{keepNext:true,outlineLevel:0}),p([run(body,23,"25354F")],0,160)])
    ]
  }]});
  fs.writeFileSync(path.join(out,name+".docx"),await Packer.toBuffer(doc));
}

async function workbook(budget) {
  const book = new Excel.Workbook();
  book.creator="Ibrahim Baig Office";
  const title = budget?"Monthly budget":"Project tracker";
  const sh = book.addWorksheet(budget?"Budget":"Tasks",{views:[{state:"frozen",ySplit:5,showGridLines:false}],pageSetup:{fitToPage:true,orientation:"landscape"}});
  const cols = budget ? ["Category","Planned","Actual","Remaining","Notes"] : ["Task","Owner","Status","Due","Notes"];
  const data=budget ? [["Housing",1250,1250],["Groceries",450,381],["Transport",160,175],["Utilities",210,188],["Health",120,90],["Dining",140,115],["Subscriptions",55,48],["Savings",500,500]] : [["Collect requirements","Alex","Done"],["Assign responsibilities","Sam","In progress"],["Review the first draft","Jo","Not started"],["Publish final version","Sam","Not started"]];
  [28,20,22,22,38].forEach((width,i)=>sh.getColumn(i+1).width=width);
  function style(row,fill,fg,bold=false,size=12){
    row.height=size>15?48:28;
    for(let i=1;i<=5;i++){
      const cell=row.getCell(i);
      cell.fill={type:"pattern",pattern:"solid",fgColor:{argb:"FF"+fill}};
      cell.font={name:"Calibri",size,bold,color:{argb:"FF"+fg}};
      cell.alignment={vertical:"middle",indent:1,horizontal:budget&&i>1&&i<5&&row.number>5?"right":"left"};
    }
  }
  function merged(n,text,bg,color,size){
    sh.mergeCells("A"+n+":E"+n);
    sh.getCell("A"+n).value=text;
    style(sh.getRow(n),bg,color,true,size);
  }
  merged(1,title,"064D40","FFFFFF",22);
  merged(2,budget?"Enter amounts in Planned and Actual. A negative balance means the category is over budget.":"Select a status from the dropdown in column C. Use the header filters to focus on one owner or status.","DCF4E7","165B48",11);
  sh.getRow(3).height=8;
  merged(4,budget?"EXPENSES AND SAVINGS":"DELIVERABLES","FFFFFF","167459",10);
  sh.getRow(5).values=cols;style(sh.getRow(5),"12785A","FFFFFF",true);
  for(let n=6;n<=25;n++){
    const row=sh.getRow(n), record=data[n-6];
    if(record)row.values=record;
    style(row,n%2?"EDF7F2":"F9FCFA","1B443B");
    if (budget){
      row.getCell(4).value={formula:'IF(COUNTA(B'+n+':C'+n+')=0,"",B'+n+'-C'+n+')',result:record?record[1]-record[2]:""};
    } else {
      row.getCell(3).dataValidation={type:"list",allowBlank:true,formulae:['"Not started,In progress,Blocked,Done"']};
      row.getCell(4).numFmt="dd mmm yyyy";
    }
  }
  sh.autoFilter="A5:E25";
  const sum=sh.getRow(26);sum.getCell(1).value=budget?"Total":"Completed tasks";
  style(sum,"CBECDD","0C543E",true);
  if(budget) {
    for(const col of ["B","C","D"]){
      const val=record=>col==="D"?record[1]-record[2]:record[col==="B"?1:2];
      sh.getCell(col+"26").value={formula:"SUM("+col+"6:"+col+"25)",result:data.reduce((s,r)=>s+val(r),0)};
      for(let r=6;r<=26;r++) sh.getCell(col+r).numFmt='"$"#,##0.00;[Red]("$"#,##0.00);"-"';
    }
  }else sum.getCell(3).value={formula:'COUNTIF(C6:C25,"Done")',result:1};
  await book.xlsx.writeFile(path.join(out,title+".xlsx"));
}

async function presentation(review) {
  const deck=new Slides();deck.layout="LAYOUT_WIDE";
  const title=review?"Quarterly review":"Project pitch";
  const bg=review?"182A4C":"78301E", accent=review?"77D3D4":"FFAB78", pale=review?"EAF4F8":"FFF1E8";
  deck.author="Ibrahim Baig Office";deck.title=title;
  deck.theme={headFontFace:"Calibri",bodyFontFace:"Calibri",lang:"en-US"};
  const content=review?[
    ["What changed","Compare results with the previous quarter.","Highlight the most important change and its impact."],
    ["Performance","Report the main metric alongside the target.","Explain the gap and what you learned."],
    ["Next quarter","Choose the priority that will have the greatest impact.","Name the owner and the first milestone."]
  ]:[
    ["The opportunity","Who has this problem?","Describe the cost of leaving it unsolved."],
    ["Our approach","Introduce the solution in one sentence.","Show how it improves the experience for the people involved."],
    ["The plan","Define a first milestone and its delivery date.","List the people and resources you need to get there."]
  ];
  for(let i=0;i<=content.length;i++){
    const slide=deck.addSlide();slide.background={color:i?pale:bg};
    const label=(text,x,y,w,h,fontSize,color,bold=false)=>slide.addText(text,{x,y,w,h,fontSize,color,bold,margin:0,fontFace:"Calibri",valign:"middle",fit:"shrink"});
    const rect=(x,y,w,h,color)=>slide.addShape(deck.ShapeType.rect,{x,y,w,h,fill:{color},line:{transparency:100}});
    if(!i){
      rect(9.3,0,4.04,7.5,accent);
      for(let j=0;j<3;j++)slide.addShape(deck.ShapeType.arc,{x:7.5+j*.5,y:1.4+j*.5,w:4.7-j,h:4.7-j,rotate:135,line:{color:"FFFFFF",width:10}});
      label(review?"BUSINESS UPDATE":"PROPOSAL",.86,.84,6,.5,16,accent,true);
      label(title,.82,2.5,8.32,1.2,52,"FFFFFF",true);
      label("Team name    /    Presentation date",.9,5.94,7,.56,19,"FFFFFF");
    }else{
      const [heading,first,second]=content[i-1];
      rect(0,0,.21,7.5,bg);
      label(title.toUpperCase(),.94,.65,8,.55,14,bg,true);
      label(heading,.9,1.45,11.5,1,44,bg,true);
      rect(.96,2.83,1.28,.09,bg);
      label(first,.95,3.45,11.25,1,29,bg,true);
      label(second,.96,4.6,10.8,1,22,bg);
      label("0"+(i+1),11.8,6.5,.7,.5,16,bg,true);
    }
  }
  await deck.writeFile({fileName:path.join(out,title+".pptx")});
}
Promise.all([
 document("Project brief","Planning    /    Team · Date","Summarize the project in two sentences. Explain who it serves and why the work matters now.",[
 ["Objective","Describe the outcome you want to achieve and how you will measure success."],
 ["Scope","List the deliverables and identify what falls outside this phase of work."],
 ["Milestones","Add the first delivery date, the owner and the decision needed to move forward."],
 ["Risks and dependencies","Identify the biggest risk and the steps you can take to reduce it."]]),
 document("Meeting notes","Team meeting    /    Date · Location","Attendees     Add names here\nFacilitator     Add meeting lead",[
 ["Agenda","What decisions do we need to make today?"],
 ["Discussion","Record the main points, open questions and tradeoffs raised by the team."],
 ["Decisions","Summarize what the team agreed to and why."],
 ["Action items","List each task with an owner and a due date."]]),
 workbook(true),workbook(false),presentation(true),presentation(false)
]).catch(e=>{console.error(e);process.exitCode=1});
